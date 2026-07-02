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
  Powerup,
}

public abstract class ChunkObject : MonoBehaviour
{
  public abstract Chunk Chunk { get; set; }
  public abstract ObjectType Type { get; } 
  public abstract object GetData();
  public abstract void LoadData(object data);

  protected TerrainView terrainView;
  protected ObjectPool<ChunkObject> chunkObjectsPool;

  void Start()
  {
    terrainView = TerrainView.Instance;
    chunkObjectsPool = terrainView.chunkObjectsPools.GetValueOrDefault(Type).pool;
  }

  protected void RemoveFromChunk()
  {
    Chunk.chunkObjects.Remove(this);
  }

  protected void RemoveFromPool()
  {
    chunkObjectsPool.Release(this);
  }
}

public class ChunkObjectData
{
  public ObjectType type;
  // position relative to chunk origin
  public float2 position;
  public object data;
}
