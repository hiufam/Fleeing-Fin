using System;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Pool;

public enum ObjectType
{
  Seeker,
  Spike,
  Sweeper,
  HealthPowerup,
  ShieldPowerup,
  CoinBundle,
  Coin,
  Powerup,
  NPC,
  ShockwavePowerup,
}

public abstract class ChunkObject : MonoBehaviour
{
  public bool active = true;
  public Chunk Chunk { get; set; }
  public abstract ObjectType Type { get; } 
  public abstract object GetData();
  public abstract void LoadData(object data);
  public abstract void LoadInitScriptableData(object data);
  public virtual void Enable()
  {
    active = true;
  }
  public virtual void Disable()
  {
    active = false;
  }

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
