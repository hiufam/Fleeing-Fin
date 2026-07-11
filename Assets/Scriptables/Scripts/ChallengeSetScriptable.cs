using UnityEngine;

[CreateAssetMenu(fileName = "ChallengeSetScriptable", menuName = "Scriptable Objects/ChallengeSetScriptable")]
public class ChallengeSetScriptable : ScriptableObject
{
  public bool loop = false;
  public bool scrabbleAfterFirstLoop = false;
  public float interval = 0.2f;
  public ChallengeScriptable[] challenges;
}
