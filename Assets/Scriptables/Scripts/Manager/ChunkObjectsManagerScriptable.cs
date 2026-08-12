using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class Items {
  public ObjectType objectType;
  public int spawnWeight;
  public int maxInstances = 99;
  public ChunkObject prefab;
  public ChunkObjectVariantDataScriptable variantData;
}

// BIG NOTE: IF ANYTHING BELONG TO A CHUNK, BUT IT INSIDE THE SCRIPTABLE
[CreateAssetMenu(fileName = "ChunkObjectsManagerScriptable", menuName = "Scriptable Objects/Manager/ChunkObjectsManagerScriptable")]
public class ChunkObjectsManagerScriptable : ScriptableObject
{
  public List<Items> items;
}
