using UnityEngine;

[CreateAssetMenu(fileName = "ChunkDifficultyScriptable", menuName = "Scriptable Objects/Difficulty/ChunkDifficultyScriptable")]
public class ChunkDifficultyScriptable : ScriptableObject
{
  public int difficultyIncreaseRate = 15;
  public ChunkDifficulty[] chunkDifficulties;
}
