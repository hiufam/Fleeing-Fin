using System;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

[Serializable]
public class ChallengeItem {
  public Vector2 positionRelativePlayer;
  public float deplay;
}

[CreateAssetMenu(fileName = "ChallengeScriptable", menuName = "Scriptable Objects/ChallengeScriptable")]
public class ChallengeScriptable : ScriptableObject
{
  public List<Items> items;
}
