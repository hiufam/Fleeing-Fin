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
  public int chunkLoopMultiplier = 15; // NOTE: Max would be 8325 before reaching float point imprecision
  

  [Header("Removal")]
  public bool removeChunks = true;
  public int removalDestinationIndex = -15;
  public int removalHeightLoopMultiplier = 0;
  public int deleteThreshold = 3;
  public int2 removalChunkIndex;
  public int2 removalAbsoluteChunkIndex;

  [Header("Player")]
  public int heightLoopMultiplier = 0;
  public int2 playerChunkIndex;
  public int2 playerAbsoluteChunkIndex;
  
  [Header("Miscs")]
  public bool loop = true;
  public int saveZonePerChunks = 20;
  public int nextCheckPointIndex;
  public int prevCheckPointIndex = 0;

  public GameObject home;
  public Shredder removalShredder;
  public Shredder removalShredderClone;
  public List<ChunkData> chunksBuffer = new List<ChunkData>();
  // Default to caching 3x3 chunks
  public ChunkCache[] chunksCache = new ChunkCache[9];
  public Dictionary<ObjectType, ChunkObjectsPool> chunkObjectsPools = new();
  
  private float chunkRectWidth;
  private float chunkRectHeight;
  private int2 prevRemovalChunkIndex;
  private int2 prevPlayerChunkIndex = new (0, -1);
  private int2 prevAbsolutePlayerChunkIndex = new (0, -1);
  private Dictionary<string, Chunk> chunks = new Dictionary<string, Chunk>();
  private Player player;
  private Vector2 playerPos;
  private Transform playerTransform;
  private Transform removalTransform;
  private Transform removalTransformClone;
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

    chunkRectWidth = chunkPrefab.rectTransform.rect.width;
    chunkRectHeight = chunkPrefab.rectTransform.rect.height;

    maxLoopHeight = chunkLoopMultiplier * chunkPrefab.chunkHeight;
    objectsManager = gameManager.chunkObjectsManager;

    playerTransform = player.transform;
    removalTransform = removalShredder.transform;
    removalTransformClone = removalShredderClone.transform;

    removalChunkIndex = GetRemovalPositionChunkIndices(removalTransform.position);
    prevRemovalChunkIndex = removalChunkIndex;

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
    playerPos = playerTransform.position;

    removalChunkIndex = GetRemovalPositionChunkIndices(removalTransform.position);
    removalAbsoluteChunkIndex = GetRemovalActualPositionChunkIndices(removalChunkIndex);
    
    playerChunkIndex = GetPositionChunkIndices(playerPos);
    playerAbsoluteChunkIndex = GetActualPositionChunkIndices(playerChunkIndex);
    
    UpdateTerrainLoop();
    UpdateRemovalPosition();
    UpdateScenery(); 
    UpdateChunks();
    UpdateChunkRemoval();

    challengeManager.CheckChallenge(playerAbsoluteChunkIndex.y);
    challengeManager.UpdateChallengeGenerateTimer(playerAbsoluteChunkIndex.y);

    prevRemovalChunkIndex = removalChunkIndex;

    prevPlayerChunkIndex = playerChunkIndex;
    prevAbsolutePlayerChunkIndex = playerAbsoluteChunkIndex;
  }

  void FixedUpdate()
  {
  }

  public int2 GetPositionChunkIndices(Vector2 pos)
  {
    int chunkIndexX = (int)Math.Floor(pos.x / chunkRectWidth);
    int chunkIndexY = (int)Math.Floor(pos.y / chunkRectHeight);

    if (!loop) return new() { x = chunkIndexX, y = chunkIndexY };

    // return new() { x = chunkIndexX, y = (chunkIndexY % chunkLoopMultiplier + chunkLoopMultiplier) % chunkLoopMultiplier };
    return new() { x = chunkIndexX, y = chunkIndexY % chunkLoopMultiplier };

  }

  public int2 GetRemovalPositionChunkIndices(Vector2 pos)
  {
    int chunkIndexX = (int)Math.Floor(pos.x / chunkRectWidth);
    int chunkIndexY = (int)Math.Floor(pos.y / chunkRectHeight);

    if (!loop) return new() { x = chunkIndexX, y = chunkIndexY };

    return new() { x = chunkIndexX, y = chunkIndexY % chunkLoopMultiplier };
  }

  public int2 GetActualPositionChunkIndices(int2 posRelative)
  {
    return new() { x = posRelative.x, y = posRelative.y + chunkLoopMultiplier * heightLoopMultiplier };
  }

  public int2 GetRemovalActualPositionChunkIndices(int2 posRelative)
  {
    return new() { x = posRelative.x, y = posRelative.y + chunkLoopMultiplier * removalHeightLoopMultiplier };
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

  private void UpdateScenery()
  {
    if (heightLoopMultiplier == 0)
    {
      home.SetActive(true);
    }
    else
    {
      home.SetActive(false);
    }
  }


  // NOTE: call this fucking sparingly
  private void UpdateTerrainLoop()
  {
    if (!loop) return;

    if (removalTransform.position.y >= maxLoopHeight)
    {
      float newY = Mathf.Max(0, removalTransform.position.y - maxLoopHeight);
      Vector2 pos = new Vector2(playerTransform.position.x, newY + 0.2f);

      removalTransform.position = pos;

      removalHeightLoopMultiplier += 1;

      // Update index based on height multiplier
      removalChunkIndex = GetRemovalPositionChunkIndices(removalTransform.position);
      removalAbsoluteChunkIndex = GetRemovalActualPositionChunkIndices(removalChunkIndex);

      if (heightLoopMultiplier > removalHeightLoopMultiplier)
      {
        removalShredderClone.gameObject.SetActive(true);
      }
      else
      {
        removalShredderClone.gameObject.SetActive(false);
      }
    }

    if (playerPos.y >= maxLoopHeight)
    {
      float newY = Mathf.Max(0, playerTransform.position.y - maxLoopHeight);

      Vector2 pos = new Vector2(playerTransform.position.x, newY + 0.2f);

      heightLoopMultiplier += 1;

      playerTransform.position = pos; 
      playerPos = pos;
      
      // Update index based on height multiplier
      playerChunkIndex = GetPositionChunkIndices(playerPos);
      playerAbsoluteChunkIndex = GetActualPositionChunkIndices(playerChunkIndex);

      if (heightLoopMultiplier > removalHeightLoopMultiplier)
      {
        removalShredderClone.gameObject.SetActive(true);
      }
      else
      {
        removalShredderClone.gameObject.SetActive(false);
      }

      GenerateChunkWithMuliplier(chunkWidth, chunkHeight, playerChunkIndex, removeCache: true);

      return;
    }

    if (playerPos.y < 0 && playerAbsoluteChunkIndex.y > 0)
    {    
      float newY = Mathf.Max(maxLoopHeight, playerTransform.position.y + maxLoopHeight);

      Vector2 pos = new Vector2(playerTransform.position.x, newY - 0.2f);

      int nextMultipiler = Math.Max(heightLoopMultiplier - 1, -1);
      
      heightLoopMultiplier = nextMultipiler;


      playerTransform.position = pos; 
      playerPos = pos;

      // Update index based on height multiplier
      playerChunkIndex = GetPositionChunkIndices(playerPos);
      playerAbsoluteChunkIndex = GetActualPositionChunkIndices(playerChunkIndex);
      
      if (heightLoopMultiplier > removalHeightLoopMultiplier)
      {
        removalShredderClone.gameObject.SetActive(true);
      }
      else
      {
        removalShredderClone.gameObject.SetActive(false);
      }

      GenerateChunkWithMuliplier(chunkWidth, chunkHeight, playerChunkIndex, removeCache: true);

      return;
    }
  }

  private void UpdateRemovalPosition()
  {
    if (!removalShredder.gameObject.activeSelf) return;

    // Handle case where player below removal
    if (playerAbsoluteChunkIndex.y < removalAbsoluteChunkIndex.y)
    {
      playerTransform.position = (Vector2)removalTransform.position + new Vector2(0, 1f);
    }

    if (removalShredderClone.gameObject.activeSelf)
    {      removalTransformClone.position = new Vector2(
        removalTransform.position.x, 
        removalTransform.position.y - maxLoopHeight
      );
    }

    if (playerAbsoluteChunkIndex.y >= nextCheckPointIndex) {
      prevCheckPointIndex = nextCheckPointIndex;

      nextCheckPointIndex += saveZonePerChunks;
      
      // Assure removal is below save zone 
      removalDestinationIndex = prevCheckPointIndex - 1;
    }

    if (removalAbsoluteChunkIndex.y >= removalDestinationIndex)
    {
      removalShredder.speed = removalShredder.newSpeed;
    }

    if (removalShredder.destination != null && removalAbsoluteChunkIndex.y >= removalDestinationIndex)
    {
      removalShredder.speed = removalShredder.newSpeed;
      removalShredder.RemoveDestination();
    }

    if (removalShredder.destination == null && removalAbsoluteChunkIndex.y < removalDestinationIndex)
    {
      if (!loop)
      {
        removalShredder.SetDestination(new Vector2(0, removalDestinationIndex * chunkRectHeight));
      }
      else
      {
        if (removalHeightLoopMultiplier < heightLoopMultiplier)
        {
          removalShredder.speed = 100f;
        }
        
        if (removalHeightLoopMultiplier == heightLoopMultiplier)
        {
          removalShredder.speed = removalShredder.newSpeed;
          removalShredder.SetDestination(new Vector2(0, removalDestinationIndex % chunkLoopMultiplier * chunkRectHeight));
        }
      }
    }
  }

  private void UpdateChunks()
  {
    if (playerChunkIndex.x != prevPlayerChunkIndex.x || 
        playerChunkIndex.y != prevPlayerChunkIndex.y)
    {
      GenerateChunkWithMuliplier(chunkWidth, chunkHeight, playerChunkIndex);
      return;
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

  private void UpdateChunkRemoval()
  {
    if (!removeChunks) return;
    if (removalChunkIndex.y != prevRemovalChunkIndex.y)
    {
      chunksBuffer.RemoveAll((data) => {
        if (removalAbsoluteChunkIndex.y - data.y > deleteThreshold) return true; 
        return false;
      });
    }
  }

  // Might need formatting instead of copy and paste, I was fucking lazy
  private void GenerateChunkWithMuliplier(int xn, int yn, int2 indices, bool ignoreRemoval = false, bool removeCache = false)
  {
    int indexX = indices.x;
    int indexY = indices.y + chunkLoopMultiplier * heightLoopMultiplier;

    int xRange = (int)Math.Floor((xn - 1) / 2f);
    int yRange = (int)Math.Floor((yn - 1) / 2f);

    if (removeCache)
    {
      foreach (var prevChunkCache in chunksCache)
      {
        if (prevChunkCache == null) continue;

        Chunk prevChunk = prevChunkCache.chunk;
        Destroy(prevChunk.gameObject);
      }
      chunksCache = new ChunkCache[chunkWidth * chunkHeight];
    } 

    // Remove any chunks that are out of player pre-defined region
    foreach (var prevChunkCache in chunksCache)
    {
      if (prevChunkCache == null) continue;
      Chunk prevChunk = prevChunkCache.chunk;

      // WARNING: Potential bugs, need to look into this
      if (!ignoreRemoval && prevChunk.y < (removalAbsoluteChunkIndex.y- deleteThreshold))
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
        prevChunkCache.chunkBufferedData.isChallenge = prevChunkData.isChallenge;
        prevChunkCache.chunkBufferedData.isSafeZone = prevChunkData.isSafeZone;
        prevChunkCache.chunkBufferedData.chunkObjects = prevChunkData.chunkObjects;
        
        Destroy(prevChunk.gameObject);
      }
    }

    ChunkCache[] newCache = new ChunkCache[chunkWidth * chunkHeight];

    int deltaY = -(maxLoopHeight * heightLoopMultiplier);

    for (int i = -xRange; i <= xRange; i++)
    {
      for (int j = -yRange; j <= yRange; j++)
      {
        int newChunkIndexX = indexX + i;
        int newChunkIndexY = indexY + j;

        int relativeChunkIndexY = indices.y + j;

        int chunkCacheIndex = i + xRange + (j + yRange) * xn;


        // WARNING: Potential bugs, need to look into this
        // If generated chunk is in deleted region below shredder -> skip that chunk
        if (!ignoreRemoval && newChunkIndexY < (removalAbsoluteChunkIndex.y - deleteThreshold))
        {
          continue;
        }

        ChunkData existingChunkBufferedData = FindBufferChunk(newChunkIndexX, newChunkIndexY, chunksBuffer);

        // New Chunks
        if (existingChunkBufferedData == null)
        {
          Vector2 chunkPos = new Vector2(
            newChunkIndexX * chunkPrefab.rectTransform.rect.width, 
            relativeChunkIndexY * chunkPrefab.rectTransform.rect.height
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
              relativeChunkIndexY * chunkPrefab.rectTransform.rect.height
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
  private void GenerateChunks(int xn, int yn, int2 indices, bool ignoreRemoval = false)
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
      if (!ignoreRemoval && prevChunk.y < (removalAbsoluteChunkIndex.y - deleteThreshold))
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
        if (!ignoreRemoval && newChunkIndexY < (removalAbsoluteChunkIndex.y - deleteThreshold))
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

    // if (chunkData != null)
    // {
    //   chunk.isChallenge = chunkData.isChallenge;
    //   chunk.isSafeZone = chunkData.isSafeZone;
    // }

    // // For every n - 1 chunks there is a safe zone 
    // // NOTE: Some objects might get despawned if they go to safe zone
    // if (indexY % saveZonePerChunks == 0) 
    //   chunk.isSafeZone = true;

    // if (!challengeManager.allowChallenge &&
    //     indexY >= challengeManager.currentChallengeChunkIndicesRange[0] && 
    //     indexY <= challengeManager.currentChallengeChunkIndicesRange[1]
    // ) chunk.isChallenge = true;
  
    // if (challengeManager.isDoingChallenge)
    // {
    //   chunk.isChallenge = true;
    // }
    

    chunk.x = indexX;
    chunk.y = indexY;
    chunk.CreateObjects(chunkData);
  
    return chunk;
  }
}
