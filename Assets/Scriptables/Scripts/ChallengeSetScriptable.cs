using UnityEngine;

[CreateAssetMenu(fileName = "ChallengeSetScriptable", menuName = "Scriptable Objects/ChallengeSetScriptable")]
public class ChallengeSetScriptable : ScriptableObject
{
  public bool loop = false;
  public bool scramble = false;
  public int seeding = 0;
  public float interval = 0.2f;
  public ChallengeScriptable[] challenges;
}
