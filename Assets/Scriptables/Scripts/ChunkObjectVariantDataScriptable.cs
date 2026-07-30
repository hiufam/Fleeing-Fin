using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class PowerupItems {
  public ObjectType objectType;
  public int spawnWeight;
  public ChunkObject prefab;
}

[CreateAssetMenu(fileName = "ChunkObjectVariantDataScriptable", menuName = "Scriptable Objects/ChunkObjectVariantDataScriptable")]
public class ChunkObjectVariantDataScriptable : ScriptableObject
{
}

[CreateAssetMenu(fileName = "SweeperVariantDataScriptable", menuName = "Scriptable Objects/SweeperVariantDataScriptable")]
public class SweeperVariantDataScriptable : ChunkObjectVariantDataScriptable
{
  public bool isClockwise;
}

[CreateAssetMenu(fileName = "CoinBundleVariantDataScriptable", menuName = "Scriptable Objects/CoinBundleVariantDataScriptable")]
public class CoinBundleVariantDataScriptable : ChunkObjectVariantDataScriptable
{
  public CoinBundleBlueprint coinBundleBlueprint;
}

[CreateAssetMenu(fileName = "PowerupVariantDataScriptable", menuName = "Scriptable Objects/PowerupVariantDataScriptable")]
public class PowerupVariantDataScriptable : ChunkObjectVariantDataScriptable
{
  public PowerupItems[] powerupItems;
}

