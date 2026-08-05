using UnityEngine;

[CreateAssetMenu(fileName = "ChunkDifficultyScriptable", menuName = "Scriptable Objects/Difficulty/ChunkDifficultyScriptable")]
public class ChunkDifficultyScriptable : ScriptableObject
{
  public int difficultyIncreaseRate = 15;
  public ChunkDifficulty[] chunkDifficulties;
}

[CreateAssetMenu(fileName = "RocketsSpawnerDifficultyScriptable", menuName = "Scriptable Objects/Difficulty/RocketsSpawnerDifficultyScriptable")]
public class RocketsSpawnerDifficultyScriptable : ScriptableObject
{
  public int rocketsSpawnerDifficultyIncreaseRate = 30;
  public RocketsSpawnerDifficulty[] rocketsSpawnerDifficulties;
}

[CreateAssetMenu(fileName = "RocketDifficultyScriptable", menuName = "Scriptable Objects/Difficulty/RocketDifficultyScriptable")]
public class RocketDifficultyScriptable : ScriptableObject
{
  public int rocketDifficultyIncreaseRate = 15;
  public RocketDifficulty[] rocketDifficulties;
}

[CreateAssetMenu(fileName = "ChallengeDifficultyScriptable", menuName = "Scriptable Objects/Difficulty/ChallengeDifficultyScriptable")]
public class ChallengeDifficultyScriptable : ScriptableObject
{
  public int challengeDifficultyIncreaseRate = 15;
  public ChallengeDifficulty[] challengeDifficulties;
}

[CreateAssetMenu(fileName = "ShredderDifficultyScriptable", menuName = "Scriptable Objects/Difficulty/ShredderDifficultyScriptable")]
public class ShredderDifficultyScriptable : ScriptableObject
{
  public int shredderDifficultyIncreaseRate = 15;
  public ShredderDifficulty[] shredderDifficulties;
}
