using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using Unity.VisualScripting;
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

public abstract class ChunkObject : MonoBehaviour, ICleanable, IDestructable
{
  public string objectPoolName;
  public bool chunkObjectActive = true;
  public Chunk Chunk { get; set; }
  public int2 chunkId;
  public abstract ObjectType Type { get; } 
  public abstract object GetData();

  public void Init(Vector3 position, Chunk chunk)
  {
    transform.position = position;
    Chunk = chunk;  

    chunkId.x = chunk.x;
    chunkId.y = chunk.y;
  }

  // This will load everytime the object is created from existing data, will not be called when the object first created
  public abstract void LoadData(object data);

  // This will only load once when the object is created for the first time
  public abstract void LoadInitData(object data);

  public virtual void EnableSound()
  {
  }

  public virtual void DisableSound()
  {
  }

  // Must manually be called
  public virtual void EnableChunkObject()
  {
    chunkObjectActive = true;
  }

  // Must manually be called
  public virtual void DisableChunkObject()
  {
    chunkObjectActive = false;
  }

  // Must manually be called
  public virtual void StartChunkObject()
  {
    GetCleaningManager().Register(this, gameObject);
  }

  public virtual void Destruct()
  {
    if (Type == ObjectType.Seeker || Type == ObjectType.Sweeper)
    {
      if (GameManager.Instance.gainCoinWhenDestroy)
      {
        Coin coin = (Coin)GetCoinPool().Get();

        coin.transform.position = gameObject.transform.position;
        coin.MoveToTargetSet(GameManager.Instance.coinCoffer);
      }

      if (GameManager.Instance.gainHeartWhenDestroy)
      {
        float chance = UnityEngine.Random.value;
        if (chance > GameManager.Instance.heartOnDestroyChance) return;

        ChunkObject heart = terrainView.chunkObjectsPools.GetValueOrDefault(ObjectType.HealthPowerup).pool.Get();

        heart.transform.position = gameObject.transform.position;
      }
    }
  }

  public void RemoveSelf()
  {
    RemoveFromChunk();
    RemoveFromPool();
  }

  protected static TerrainView terrainView;
  protected static ObjectsCleaningManager cleaningManager;
  protected ChunkObjectsPool chunkObjectsPool;
  protected ObjectPool<ChunkObject> coinsPool;

  protected ObjectPool<ChunkObject> GetCoinPool()
  {
    if (coinsPool != null) return coinsPool;
    coinsPool = GetTerrainView().chunkObjectsPools.GetValueOrDefault(ObjectType.Coin).pool;
    
    return coinsPool;
  }

  protected ChunkObjectsPool GetObjectsPool()
  {
    if (chunkObjectsPool != null) return chunkObjectsPool;
    chunkObjectsPool = GetTerrainView().chunkObjectsPools.GetValueOrDefault(Type);

    return chunkObjectsPool;
  }

  protected TerrainView GetTerrainView()
  {
    if (terrainView != null) return terrainView;
    terrainView = TerrainView.Instance;

    return terrainView;
  }

  protected ObjectsCleaningManager GetCleaningManager()
  {
    if (cleaningManager != null) return cleaningManager;
    cleaningManager = ObjectsCleaningManager.Instance;

    return cleaningManager;
  }

  protected void RemoveFromChunk()
  {
    if (Chunk == null) return;
    Chunk.chunkObjects.Remove(this);
    Chunk = null;
  }

  protected void RemoveFromPool()
  {
    if (!gameObject.activeSelf) return;
    GetObjectsPool().pool.Release(this);
  }
}

public class ChunkObjectData
{
  public ObjectType type;
  // position relative to chunk origin
  public float2 position;
  public object data;
}
