using System;
using System.Collections.Generic;
using UnityEngine;

public struct GenericPowerupData
{
  
}

[Serializable]
public class PowerupItem {
  public int spawnWeight;
  public Powerup prefab;
}

public class GenericPowerup : Powerup
{
  public override ObjectType Type => ObjectType.Powerup;

  public override PowerupType PowerupType => PowerupType.GeneticPowerup;

  public override void LoadInitScriptableData(object data)
  {
    PowerupVariantDataScriptable powerupVariant = (PowerupVariantDataScriptable)data;
    PowerupItem[] powerupItems = powerupVariant.powerupItems;
    
    PowerupItem powerupItem = PickItem(powerupItems);

    if (powerupItem != null)
    {
      ObjectType objectType = powerupItem.prefab.Type;

      ChunkObjectsPool chunkObjectsPool = GetTerrainView().chunkObjectsPools.GetValueOrDefault(objectType);
      ChunkObject o = chunkObjectsPool.pool.Get();

      o.transform.position = transform.position;
      o.Chunk = Chunk;

      Chunk.chunkObjects.Add(o);
    }
  }

  private PowerupItem PickItem(PowerupItem[] items)
  {
    int totalWeight = 0;

    foreach (PowerupItem item in items)
    {
      totalWeight += item.spawnWeight;
    }

    int roll = UnityEngine.Random.Range(0, totalWeight);

    int cumulative = 0;
    foreach (PowerupItem item in items)
    {
      cumulative += item.spawnWeight;
      if (roll < cumulative)
      {
        return item;
      }
    }

    return null;
  }
}