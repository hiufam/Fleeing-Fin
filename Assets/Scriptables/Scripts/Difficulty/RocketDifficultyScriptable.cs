using UnityEngine;

[CreateAssetMenu(fileName = "RocketDifficultyScriptable", menuName = "Scriptable Objects/Difficulty/RocketDifficultyScriptable")]
public class RocketDifficultyScriptable : ScriptableObject
{
  public int rocketDifficultyIncreaseRate = 15;
  public RocketDifficulty[] rocketDifficulties;
}
