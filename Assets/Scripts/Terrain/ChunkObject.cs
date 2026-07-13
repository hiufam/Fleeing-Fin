using System;
using System.Collections.Generic;
using System.Net.Security;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Pool;

public enum ObjectType
{
  Seeker,
  Spike,
  Sweeper,
  HealthPowerup,
  CoinBundle,
  Coin,
  Powerup,
}

public abstract class ChunkObject : MonoBehaviour
{
  public abstract Chunk Chunk { get; set; }
  public abstract ObjectType Type { get; } 
  public abstract object GetData();
  public abstract void LoadData(object data);
  public abstract void LoadInitScriptableData(object data);

  protected TerrainView terrainView;
  protected ObjectPool<ChunkObject> chunkObjectsPool;

  protected ObjectPool<ChunkObject> GetObjectsPool()
  {
    if (chunkObjectsPool != null) return chunkObjectsPool;
    chunkObjectsPool = GetTerrainView().chunkObjectsPools.GetValueOrDefault(Type).pool;

    return chunkObjectsPool;
  }

  protected TerrainView GetTerrainView()
  {
    if (terrainView != null) return terrainView;
    terrainView = TerrainView.Instance;

    return terrainView;
  }

  protected void RemoveFromChunk()
  {
    Chunk.chunkObjects.Remove(this);
  }

  protected void RemoveFromPool()
  {
    GetObjectsPool().Release(this);
  }
}

public class ChunkObjectData
{
  public ObjectType type;
  // position relative to chunk origin
  public float2 position;
  public object data;
}
