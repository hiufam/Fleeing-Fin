using UnityEngine;


[CreateAssetMenu(fileName = "ChallengeDifficultyScriptable", menuName = "Scriptable Objects/Difficulty/ChallengeDifficultyScriptable")]
public class ChallengeDifficultyScriptable : ScriptableObject
{
  public int challengeDifficultyIncreaseRate = 15;
  public ChallengeDifficulty[] challengeDifficulties;
}
