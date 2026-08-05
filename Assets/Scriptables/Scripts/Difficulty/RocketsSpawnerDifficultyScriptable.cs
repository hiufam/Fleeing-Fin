using UnityEngine;

[CreateAssetMenu(fileName = "RocketsSpawnerDifficultyScriptable", menuName = "Scriptable Objects/Difficulty/RocketsSpawnerDifficultyScriptable")]
public class RocketsSpawnerDifficultyScriptable : ScriptableObject
{
  public int rocketsSpawnerDifficultyIncreaseRate = 30;
  public RocketsSpawnerDifficulty[] rocketsSpawnerDifficulties;
}
