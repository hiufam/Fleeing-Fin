using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ChunkObjectVariantDataScriptable", menuName = "Scriptable Objects/Variant/ChunkObjectVariantDataScriptable")]
public class ChunkObjectVariantDataScriptable : ScriptableObject
{
}

[CreateAssetMenu(fileName = "SweeperVariantDataScriptable", menuName = "Scriptable Objects/Variant/SweeperVariantDataScriptable")]
public class SweeperVariantDataScriptable : ChunkObjectVariantDataScriptable
{
  public bool isClockwise;
}

[CreateAssetMenu(fileName = "CoinBundleVariantDataScriptable", menuName = "Scriptable Objects/Variant/CoinBundleVariantDataScriptable")]
public class CoinBundleVariantDataScriptable : ChunkObjectVariantDataScriptable
{
  public CoinBundleBlueprint coinBundleBlueprint;
}

[CreateAssetMenu(fileName = "PowerupVariantDataScriptable", menuName = "Scriptable Objects/Variant/PowerupVariantDataScriptable")]
public class PowerupVariantDataScriptable : ChunkObjectVariantDataScriptable
{
  public PowerupItem[] powerupItems;
}

