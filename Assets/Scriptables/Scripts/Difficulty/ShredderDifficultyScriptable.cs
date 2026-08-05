using UnityEngine;

[CreateAssetMenu(fileName = "ShredderDifficultyScriptable", menuName = "Scriptable Objects/Difficulty/ShredderDifficultyScriptable")]
public class ShredderDifficultyScriptable : ScriptableObject
{
  public int shredderDifficultyIncreaseRate = 15;
  public ShredderDifficulty[] shredderDifficulties;
}
