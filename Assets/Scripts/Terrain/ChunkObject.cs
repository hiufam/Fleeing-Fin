using Unity.Mathematics;
using UnityEngine;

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

  protected void RemoveFromChunk()
  {
    Chunk.chunkObjects.Remove(this);
  }
}

public class ChunkObjectData
{
  public ObjectType type;
  // position relative to chunk origin
  public float2 position;
  public object data;
}
