using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class NPCItem {
  public NPC prefab;
}

[CreateAssetMenu(fileName = "NPCManagerScriptable", menuName = "Scriptable Objects/Manager/NPCManagerScriptable")]
public class NPCManagerScriptable : ScriptableObject
{
  public List<NPCItem> items;
}
