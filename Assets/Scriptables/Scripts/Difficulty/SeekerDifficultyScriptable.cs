using UnityEngine;

[CreateAssetMenu(fileName = "SeekerDifficultyScriptable", menuName = "Scriptable Objects/Difficulty/SeekerDifficultyScriptable")]
public class SeekerDifficultyScriptable : ScriptableObject
{
  public int seekerDifficultyIncreaseRate = 15;
  public SeekerDifficulty[] seekerDifficulties;
}
