using System;
using System.Collections.Generic;
using UnityEngine;

// BIG NOTE: IF ANYTHING BELONG TO A CHUNK, BUT IT INSIDE THE SCRIPTABLE
[CreateAssetMenu(fileName = "CustomChunksManagerScriptable", menuName = "Scriptable Objects/Manager/CustomChunksManagerScriptable")]
public class CustomChunksManagerScriptable : ScriptableObject
{
  public CustomChunkScriptable[] items;
}
