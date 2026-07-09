using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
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
  // Odd number only
  // [SerializeField] private int chunkSize = 5; 
  [SerializeField] private int chunkWidth = 5; 
  [SerializeField] private int chunkHeight = 3; 
  
  public int saveZonePerChunks = 20;

  [Header("Challenge Chunk")]
  public int challengeZoneSize = 10;
  public float challengeInterval = 1f;
  public bool allowChallenge = false;
  public bool challengeCompleted = true;

  [Header("Miscs")]
  public int2 playerChunkIndex;
  public int nextCheckPointIndex;
  public int prevCheckPointIndex = 0;
  public ChunkObjectsManagerScriptable objectsManager;
  public Shredder removalShredder;
  public Shredder challengeShredder;
  public List<ChunkData> chunksBuffer = new List<ChunkData>();
  // Default to caching 3x3 chunks
  public ChunkCache[] chunksCache = new ChunkCache[9];
  public Dictionary<ObjectType, ChunkObjectsPool> chunkObjectsPools = new();
  
  private Dictionary<string, Chunk> chunks = new Dictionary<string, Chunk>();
  private int2? prevPlayerChunkIndex = null;
  private int challengeZoneYLocalMaxStartIndex;
  private int challengeZoneYStartIndex;
  private int lastestChallengeCompleted = 0; // for safe gate
  private float challengeGenerateTimer = 0f;
  private int2 currentChallengeChunkIndicesRange = int2.zero;
  private Player player;
  private Vector2 playerPos;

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

    // chunksCache = new ChunkCache[(int)Mathf.Pow(chunkSize , 2)];
    chunksCache = new ChunkCache[chunkWidth * chunkHeight];

    // Start from 1 because 0 index is reserved for safe zone
    challengeZoneYLocalMaxStartIndex = saveZonePerChunks - challengeZoneSize - 1;

    // Check point is above save zone
    nextCheckPointIndex = saveZonePerChunks + 1;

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

    UpdateChunks();
    UpdateChallengeGenerateTimer();
    UpdateShredderPosition();

    prevPlayerChunkIndex = playerChunkIndex;
  }

  public int2 GetPositionChunkIndices(Vector2 pos)
  {
    int chunkIndexX = (int)Math.Floor(pos.x / chunkPrefab.rectTransform.rect.width);
    int chunkIndexY = (int)Math.Floor(pos.y / chunkPrefab.rectTransform.rect.height);
    return new() { x = chunkIndexX, y = chunkIndexY };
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

  public void CompleteChallenge()
  {
    lastestChallengeCompleted = currentChallengeChunkIndicesRange[1];
    challengeCompleted = true;
    allowChallenge = true;
  }

  private void UpdateShredderPosition()
  {
    if (playerChunkIndex.y >= nextCheckPointIndex) {
      prevCheckPointIndex = nextCheckPointIndex;

      // Assure removal is below save zone 
      if (removalShredder != null && removalShredder.chunkIndex.y < nextCheckPointIndex - 1)
      {
        // WARNING: Magic number here is chunk height
        // Set destination to save zone
        removalShredder.SetDestination(new Vector2(0, (nextCheckPointIndex - 1) * 12));
      }

      nextCheckPointIndex += saveZonePerChunks;
    }
  }

  private void UpdateChunks()
  {
    if (prevPlayerChunkIndex == null || 
        playerChunkIndex.x != prevPlayerChunkIndex.Value.x || 
        playerChunkIndex.y != prevPlayerChunkIndex.Value.y)
    {
      // Note: Odd number only
      GenerateChunks(chunkWidth, chunkHeight, playerPos);
      // chunksBuffer.RemoveAll((data) => indices.y - data.y > 2);
    }

    if (playerChunkIndex.y > currentChallengeChunkIndicesRange[1])
    {
      CompleteChallenge();
    }
  }

  private void UpdateChallengeGenerateTimer()
  {
    if (!allowChallenge || !challengeCompleted) return;
    if (playerChunkIndex.y < lastestChallengeCompleted) return;

    challengeGenerateTimer += Time.deltaTime;
    if (challengeGenerateTimer > challengeInterval)
    {
      allowChallenge = false;
      challengeCompleted = false;
      challengeGenerateTimer = 0f;

      // Start with 1 because 0 is reserved for safe zone
      challengeZoneYStartIndex = UnityEngine.Random.Range(1, challengeZoneYLocalMaxStartIndex + 1);
      
      int nextChallengeChunkIndex = (playerChunkIndex.y / saveZonePerChunks + 1) * saveZonePerChunks;
      int nextChallengeStartIndex = nextChallengeChunkIndex + challengeZoneYStartIndex;

      currentChallengeChunkIndicesRange[0] = nextChallengeStartIndex;
      currentChallengeChunkIndicesRange[1] = nextChallengeStartIndex + challengeZoneSize;
    
      // Debug.Log(string.Format("Challenge start at: {0} and {1}", currentChallengeChunkIndicesRange[0], currentChallengeChunkIndicesRange[1]));
    }
  }

  /// <summary>
  /// Generate surrounding chunks 
  /// </summary>
  private void GenerateChunks(int xn, int yn, Vector2 pos, bool ignoreRemovalShredder = false)
  {
    int2 indices = GetPositionChunkIndices(pos);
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

      if (!allowChallenge &&
          indexY >= currentChallengeChunkIndicesRange[0] && 
          indexY <= currentChallengeChunkIndicesRange[1]
      ) chunk.isChallenge = true;    
    }
    
    chunk.x = indexX;
    chunk.y = indexY;
    chunk.CreateObjects(chunkData);
  
    return chunk;
  }
}
