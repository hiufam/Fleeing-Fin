using System;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Pool;

// Do this so cached chunk can be linked with buffered chunk data (Why am I doing this ?)
public class ChunkCache
{
  public Chunk chunk;
  public ChunkData chunkBufferedData;
}

public class TerrainView : MonoBehaviour
{
  [SerializeField] private Chunk chunkPrefab;
  [SerializeField] private Player player;
  // Odd number only
  // [SerializeField] private int chunkSize = 5; 
  [SerializeField] private int chunkWidth = 5; 
  [SerializeField] private int chunkHeight = 3; 
  
  public int saveZonePerChunks = 21;
  public ChunkObjectsManagerScriptable objectsManager;
  public List<ChunkData> chunksBuffer = new List<ChunkData>();
  // Default to caching 3x3 chunks
  public ChunkCache[] chunksCache = new ChunkCache[9];
  public Dictionary<ObjectType, ChunkObjectsPool> chunkObjectsPools = new();
  private Dictionary<string, Chunk> chunks = new Dictionary<string, Chunk>();
  private int2? prevPlayerChunkIndex = null;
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
    Vector2 playerPos = player.transform.position;
    int2 indices = GetPositionChunkIndices(playerPos);

    if (prevPlayerChunkIndex == null || indices.x != prevPlayerChunkIndex.Value.x || indices.y != prevPlayerChunkIndex.Value.y)
    {
      // chunksBuffer.RemoveAll((data) => indices.y - data.y > 2);
      // Note: Odd number only
      GenerateChunks(chunkWidth, chunkHeight, playerPos);
    }
    prevPlayerChunkIndex = indices;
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


  /// <summary>
  /// Generate surrounding chunks 
  /// </summary>
  private void GenerateChunks(int xn, int yn, Vector2 pos)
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

    // ChunkCache[] newCache = new ChunkCache[(int)Mathf.Pow(chunkSize , 2)];
    ChunkCache[] newCache = new ChunkCache[chunkWidth * chunkHeight];

    for (int i = -xRange; i <= xRange; i++)
    {
      for (int j = -yRange; j <= yRange; j++)
      {
        int newChunkIndexX = indexX + i;
        int newChunkIndexY = indexY + j;
        int chunkCacheIndex = i + xRange + (j + yRange) * xn;

        ChunkData existingChunkBufferedData = FindBufferChunk(newChunkIndexX, newChunkIndexY, chunksBuffer);

        if (existingChunkBufferedData == null)
        {
          Vector2 chunkPos = new Vector2(newChunkIndexX * chunkPrefab.rectTransform.rect.width, newChunkIndexY * chunkPrefab.rectTransform.rect.height);
          Chunk chunk = Instantiate(chunkPrefab, chunkPos, Quaternion.identity);

          chunk.x = newChunkIndexX;
          chunk.y = newChunkIndexY;
          chunk.CreateObjects();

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
            Chunk chunk = Instantiate(chunkPrefab, chunkPos, Quaternion.identity);

            chunk.x = newChunkIndexX;
            chunk.y = newChunkIndexY;
            chunk.CreateObjects(existingChunkBufferedData);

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
}
