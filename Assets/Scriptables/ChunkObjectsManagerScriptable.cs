using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class Items {
  public ObjectType objectType;
  public int spawnWeight;
  public ChunkObject prefab;
  public ChunkObjectVariantDataScriptable variantData;
}

[CreateAssetMenu(fileName = "ChunkObjectsManagerScriptable", menuName = "Scriptable Objects/ChunkObjectsManagerScriptable")]
public class ChunkObjectsManagerScriptable : ScriptableObject
{
  public List<Items> items;
}
