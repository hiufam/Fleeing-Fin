using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

// Do this so cached chunk can be linked with buffered chunk data (Why am I doing this ?)
public class ChunkCache
{
  public Chunk chunk;
  public ChunkData chunkBufferedData;
}

public class TerrainView : MonoBehaviour
{
  [Header("Default Chunk Data")]
  [SerializeField] private Chunk chunkPrefab;
  [SerializeField] private int chunkWidth = 5; 
  [SerializeField] private int chunkHeight = 3; 
  
  public int saveZonePerChunks = 20;


  [Header("Miscs")]
  public bool loop = true;
  public int heightLoopMultiplier = 0;
  public int chunkLoopMultiplier = 15; // NOTE: Max would be 8325 before reaching float precision overflow
  public int2 playerChunkIndex;
  public int2 playerAbsoluteChunkIndex;
  public int nextCheckPointIndex;
  public int prevCheckPointIndex = 0;
  public Shredder removalShredder;
  public List<ChunkData> chunksBuffer = new List<ChunkData>();
  // Default to caching 3x3 chunks
  public ChunkCache[] chunksCache = new ChunkCache[9];
  public Dictionary<ObjectType, ChunkObjectsPool> chunkObjectsPools = new();
  
  private Dictionary<string, Chunk> chunks = new Dictionary<string, Chunk>();
  private int2? prevPlayerChunkIndex = null;
  private Player player;
  private Vector2 playerPos;
  private ChunkObjectsManagerScriptable objectsManager;
  private ChallengeManager challengeManager;
  private GameManager gameManager;
  private int maxLoopHeight;

  // Singleton
  private static TerrainView instance;
  public static TerrainView Instance
  {
    get
    {
      if (instance == null)
      {
        instance = FindAnyObjectByType<TerrainView>();

        if (instance == null)
        {
          GameObject go = new GameObject(typeof(TerrainView).Name);
          instance = go.AddComponent<TerrainView>();
        }
      }
      return instance;
    }
  }


  void Start()
  {
    player = Player.GetPlayers()[0];
    challengeManager = ChallengeManager.Instance;
    gameManager = GameManager.Instance;

    maxLoopHeight = chunkLoopMultiplier * chunkPrefab.chunkHeight;
    objectsManager = gameManager.chunkObjectsManager;

    // chunksCache = new ChunkCache[(int)Mathf.Pow(chunkSize , 2)];
    chunksCache = new ChunkCache[chunkWidth * chunkHeight];

    // Initialize pools of chunk objects
    foreach (var item in objectsManager.items)
    {
      if (chunkObjectsPools.ContainsKey(item.objectType)) continue;

      ChunkObjectsPool chunkObjectsPool = new(item.prefab);
      chunkObjectsPools.Add(item.objectType, chunkObjectsPool);
    }
  }

  void Update()
  {
    playerPos = player.transform.position;
    playerChunkIndex = GetPositionChunkIndices(playerPos);
    playerAbsoluteChunkIndex = GetActualPositionChunkIndices();

    UpdateShredderPosition();
    UpdateChunks();

    challengeManager.CheckChallenge(playerChunkIndex.y);
    challengeManager.UpdateChallengeGenerateTimer(playerChunkIndex.y);

    prevPlayerChunkIndex = playerChunkIndex;
  }

  void FixedUpdate()
  {
    UpdateTerrainLoop();  
  }

  public int2 GetPositionChunkIndices(Vector2 pos)
  {
    int chunkIndexX = (int)Math.Floor(pos.x / chunkPrefab.rectTransform.rect.width);
    int chunkIndexY = (int)Math.Floor(pos.y / chunkPrefab.rectTransform.rect.height);
    return new() { x = chunkIndexX, y = chunkIndexY };
  }

  public int2 GetActualPositionChunkIndices()
  {
    int2 posRelative = playerChunkIndex;
    return new() { x = posRelative.x, y = posRelative.y + chunkLoopMultiplier * heightLoopMultiplier };
  }

  public Dictionary<string, Chunk> GetChunks()
  {
    return chunks;
  }

  public int[] GetChunkIndices(string id)
  {
    string[] indices = id.Split('_');
    return new int[] { int.Parse(indices[0]), int.Parse(indices[1]) };
  }

  public void RemoveChunk(string id)
  {
    Chunk chunk = chunks[id];
    chunks.Remove(id);
    Destroy(chunk.gameObject);
  }

  public ChunkCache FindCacheChunk(int x, int y, ChunkCache[] cache)
  {
    foreach (ChunkCache chunkCache in cache)
    {
      if (chunkCache == null) continue;
      if (chunkCache.chunk.x == x && chunkCache.chunk.y == y)
      {
        return chunkCache;
      }
    }

    return null;
  }

  public ChunkData FindBufferChunk(int x, int y, List<ChunkData> buffer)
  {
    foreach (ChunkData chunk in buffer)
    {
      if (chunk.x == x && chunk.y == y)
      {
        return chunk;
      }
    }

    return null;
  }

  private void UpdateTerrainLoop()
  {
    if (!loop) return;

    if (playerChunkIndex.y > chunkLoopMultiplier && playerPos.y > maxLoopHeight)
    {      
      Vector2 pos = new Vector2(
        player.transform.position.x,
        Mathf.Max(0, player.transform.position.y - maxLoopHeight)
      ); 

      player.transform.position = pos; 
      playerPos = pos;

      heightLoopMultiplier += 1;
      
      // NOTE: this is called twice (From Update and FixedUpdate)
      GenerateChunkWithMuliplier(chunkWidth, chunkHeight, playerChunkIndex);

      return;
    }

    if (playerChunkIndex.y < 0 && playerPos.y < 0)
    {    
      Vector2 pos = new Vector2(
        player.transform.position.x,
        Mathf.Max(maxLoopHeight, player.transform.position.y + maxLoopHeight)
      ); 

      player.transform.position = pos; 
      playerPos = pos;

      heightLoopMultiplier = Math.Max(heightLoopMultiplier - 1, -1);

      GenerateChunkWithMuliplier(chunkWidth, chunkHeight, playerChunkIndex);
      return;
    }
  }

  private void UpdateShredderPosition()
  {
    if (playerChunkIndex.y >= nextCheckPointIndex) {
      prevCheckPointIndex = nextCheckPointIndex;

      // Assure removal is below save zone 
      if (removalShredder != null && removalShredder.chunkIndex.y < nextCheckPointIndex - 1)
        removalShredder.SetDestination(new Vector2(0, (nextCheckPointIndex - 1) * chunkPrefab.chunkHeight));

      nextCheckPointIndex += saveZonePerChunks;
    }
  }

  private void UpdateChunks()
  {
    if (prevPlayerChunkIndex == null || 
        playerChunkIndex.x != prevPlayerChunkIndex.Value.x || 
        playerChunkIndex.y != prevPlayerChunkIndex.Value.y)
    {

      // Debug.Log("Change");

      // GenerateChunks(chunkWidth, chunkHeight, playerChunkIndex);
      GenerateChunkWithMuliplier(chunkWidth, chunkHeight, playerChunkIndex);
    }


  }

  private IEnumerator ChangeHeightLoopMultiplier(int value)
  {
    float elapsedTime = 0f;
    while (elapsedTime < 1f)
    {
      elapsedTime += Time.deltaTime;

      yield return null;
    }

    heightLoopMultiplier += value;
  }

  // Might need formatting instead of copy and paste, I was fucking lazy
  private void GenerateChunkWithMuliplier(int xn, int yn, int2 indices, bool ignoreRemovalShredder = false)
  {
    int indexX = indices.x;
    int indexY = indices.y + chunkLoopMultiplier * heightLoopMultiplier;

    int xRange = (int)Math.Floor((xn - 1) / 2f);
    int yRange = (int)Math.Floor((yn - 1) / 2f);

    // Remove any chunks that are out of player pre-defined region
    foreach (var prevChunkCache in chunksCache)
    {
      if (prevChunkCache == null) continue;
      Chunk prevChunk = prevChunkCache.chunk;

      // WARNING: Potential bugs, need to look into this
      if (!ignoreRemovalShredder && prevChunk.y < (removalShredder.chunkIndex.y - removalShredder.deleteThreshold))
      {
        Destroy(prevChunk.gameObject);
        continue;
      }

      if (prevChunk.x < indexX - xRange || prevChunk.x > indexX + xRange || prevChunk.y < indexY - yRange || prevChunk.y > indexY + yRange)
      {
        // Update buffered data before deleting chunk (Have to do it one-by-one for each attribute for some reason)
        ChunkData prevChunkData = prevChunk.GetData();
        prevChunkCache.chunkBufferedData.x = prevChunkData.x;
        prevChunkCache.chunkBufferedData.y = prevChunkData.y;
        prevChunkCache.chunkBufferedData.chunkObjects = prevChunkData.chunkObjects;
        
        Destroy(prevChunk.gameObject);
      }
    }

    ChunkCache[] newCache = new ChunkCache[chunkWidth * chunkHeight];

    for (int i = -xRange; i <= xRange; i++)
    {
      for (int j = -yRange; j <= yRange; j++)
      {
        int newChunkIndexX = indexX + i;
        int newChunkIndexY = indexY + j;
        int chunkCacheIndex = i + xRange + (j + yRange) * xn;

        int deltaY = -(maxLoopHeight * heightLoopMultiplier);

        // WARNING: Potential bugs, need to look into this
        // If generated chunk is in deleted region below shredder -> skip that chunk
        if (!ignoreRemovalShredder && newChunkIndexY < (removalShredder.chunkIndex.y - removalShredder.deleteThreshold))
          continue;

        ChunkData existingChunkBufferedData = FindBufferChunk(newChunkIndexX, newChunkIndexY, chunksBuffer);

        // New Chunks
        if (existingChunkBufferedData == null)
        {
          Vector2 chunkPos = new Vector2(
            newChunkIndexX * chunkPrefab.rectTransform.rect.width, 
            newChunkIndexY * chunkPrefab.rectTransform.rect.height + deltaY
          );
          Chunk chunk = CreateChunk(newChunkIndexX, newChunkIndexY, chunkPos);

          ChunkData chunkData = chunk.GetData();

          chunksBuffer.Add(chunkData);

          newCache[chunkCacheIndex] = new()
          {
            chunk = chunk,
            chunkBufferedData = chunkData,
          };
        }
        else
        {
          // Using previou cached chunk if exist
          ChunkCache cachedChunk = FindCacheChunk(newChunkIndexX, newChunkIndexY, chunksCache);
          if (cachedChunk != null)
          {
            newCache[chunkCacheIndex] = cachedChunk;
          }
          else // Create a new one with buffered data
          {
            Vector2 chunkPos = new Vector2(
              newChunkIndexX * chunkPrefab.rectTransform.rect.width, 
              newChunkIndexY * chunkPrefab.rectTransform.rect.height + deltaY
            );

            Chunk chunk = CreateChunk(newChunkIndexX, newChunkIndexY, chunkPos, existingChunkBufferedData);

            newCache[chunkCacheIndex] = new()
            {
              chunk = chunk,
              chunkBufferedData = existingChunkBufferedData,
            };
          }
        }
      }
    }

    // Update with new cache
    chunksCache = newCache;
  }

  /// <summary>
  /// Generate surrounding chunks 
  /// </summary>
  private void GenerateChunks(int xn, int yn, int2 indices, bool ignoreRemovalShredder = false)
  {
    int indexX = indices.x;
    int indexY = indices.y;

    int xRange = (int)Math.Floor((xn - 1) / 2f);
    int yRange = (int)Math.Floor((yn - 1) / 2f);

    // Remove any chunks that are out of player pre-defined region
    foreach (var prevChunkCache in chunksCache)
    {
      if (prevChunkCache == null) continue;
      Chunk prevChunk = prevChunkCache.chunk;

      // WARNING: Potential bugs, need to look into this
      if (!ignoreRemovalShredder && prevChunk.y < (removalShredder.chunkIndex.y - removalShredder.deleteThreshold))
      {
        Destroy(prevChunk.gameObject);
        continue;
      }

      if (prevChunk.x < indexX - xRange || prevChunk.x > indexX + xRange || prevChunk.y < indexY - yRange || prevChunk.y > indexY + yRange)
      {
        // Update buffered data before deleting chunk (Have to do it one-by-one for each attribute for some reason)
        ChunkData prevChunkData = prevChunk.GetData();
        prevChunkCache.chunkBufferedData.x = prevChunkData.x;
        prevChunkCache.chunkBufferedData.y = prevChunkData.y;
        prevChunkCache.chunkBufferedData.chunkObjects = prevChunkData.chunkObjects;
        
        Destroy(prevChunk.gameObject);
      }
    }

    ChunkCache[] newCache = new ChunkCache[chunkWidth * chunkHeight];

    for (int i = -xRange; i <= xRange; i++)
    {
      for (int j = -yRange; j <= yRange; j++)
      {
        int newChunkIndexX = indexX + i;
        int newChunkIndexY = indexY + j;
        int chunkCacheIndex = i + xRange + (j + yRange) * xn;

        // WARNING: Potential bugs, need to look into this
        // If generated chunk is in deleted region below shredder -> skip that chunk
        if (!ignoreRemovalShredder && newChunkIndexY < (removalShredder.chunkIndex.y - removalShredder.deleteThreshold))
          continue;

        ChunkData existingChunkBufferedData = FindBufferChunk(newChunkIndexX, newChunkIndexY, chunksBuffer);

        // New Chunks
        if (existingChunkBufferedData == null)
        {
          Vector2 chunkPos = new Vector2(newChunkIndexX * chunkPrefab.rectTransform.rect.width, newChunkIndexY * chunkPrefab.rectTransform.rect.height);
          Chunk chunk = CreateChunk(newChunkIndexX, newChunkIndexY, chunkPos);

          ChunkData chunkData = chunk.GetData();

          chunksBuffer.Add(chunkData);

          newCache[chunkCacheIndex] = new()
          {
            chunk = chunk,
            chunkBufferedData = chunkData,
          };
        }
        else
        {
          // Using previou cached chunk if exist
          ChunkCache cachedChunk = FindCacheChunk(newChunkIndexX, newChunkIndexY, chunksCache);
          if (cachedChunk != null)
          {
            newCache[chunkCacheIndex] = cachedChunk;
          }
          else // Create a new one with buffered data
          {
            Vector2 chunkPos = new Vector2(newChunkIndexX * chunkPrefab.rectTransform.rect.width, newChunkIndexY * chunkPrefab.rectTransform.rect.height);
            Chunk chunk = CreateChunk(newChunkIndexX, newChunkIndexY, chunkPos, existingChunkBufferedData);

            newCache[chunkCacheIndex] = new()
            {
              chunk = chunk,
              chunkBufferedData = existingChunkBufferedData,
            };
          }
        }
      }
    }

    // Update with new cache
    chunksCache = newCache;
  }

  private Chunk CreateChunk(int indexX, int indexY, Vector2 chunkPos, ChunkData chunkData = null)
  {
    Chunk chunk = Instantiate(chunkPrefab, chunkPos, Quaternion.identity);

    if (chunkData == null)
    {
      // For every n - 1 chunks there is a safe zone 
      // NOTE: Some objects might get despawned if they go to safe zone
      if (indexY % saveZonePerChunks == 0) 
        chunk.isSafeZone = true;

      if (challengeManager.isDoingChallenge || (!challengeManager.allowChallenge &&
          indexY >= challengeManager.currentChallengeChunkIndicesRange[0] && 
          indexY <= challengeManager.currentChallengeChunkIndicesRange[1])
      ) chunk.isChallenge = true;
    }
    
    chunk.x = indexX;
    chunk.y = indexY;
    chunk.CreateObjects(chunkData);
  
    return chunk;
  }
}
