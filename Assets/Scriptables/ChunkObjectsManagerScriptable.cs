using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class Items {
  public ObjectType objectType;
  public int spawnRate;
  public ChunkObject prefab;
}

[CreateAssetMenu(fileName = "ChunkObjectsManagerScriptable", menuName = "Scriptable Objects/ChunkObjectsManagerScriptable")]
public class ChunkObjectsManagerScriptable : ScriptableObject
{
  public List<Items> items;
}
