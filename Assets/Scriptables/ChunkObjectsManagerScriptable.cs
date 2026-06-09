using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class Items {
  public int spawnRate;
  public GameObject prefab;
}

[CreateAssetMenu(fileName = "ChunkObjectsManagerScriptable", menuName = "Scriptable Objects/ChunkObjectsManagerScriptable")]
public class ChunkObjectsManagerScriptable : ScriptableObject
{
  public List<Items> items;
}
