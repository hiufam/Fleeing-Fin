using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class ChallengeItem {
  public Vector2 spawnPosition;
  public Vector2[] movePositions;
  public EnemyType type;
  public float deplay;
}

[CreateAssetMenu(fileName = "ChallengeScriptable", menuName = "Scriptable Objects/ChallengeScriptable")]
public class ChallengeScriptable : ScriptableObject
{
  public List<ChallengeItem> ChallengeItems;
}
