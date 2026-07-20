using UnityEngine;

public class GameManager : MonoBehaviour
{
  public int difficulty = 0;
  public bool gameStart = false;

  [Header("Chunk")]
  public ChunkDifficulty[] chunkDifficulties;
  public ChunkObjectsManagerScriptable chunkObjectsManager;
  public NPCManagerScriptable NPCManager;
  public ChunkSpritesManagerScriptable chunkSpritesManager;
  public CustomChunkScriptable customChunkScriptable;

  private static GameManager instance;
  
  public static GameManager Instance
  {
    get
    {
      if (instance == null)
      {
        instance = FindAnyObjectByType<GameManager>();

        if (instance == null)
        {
          GameObject go = new GameObject(typeof(GameManager).Name);
          instance = go.AddComponent<GameManager>();
        }
      }
      return instance;
    }
  }

  public void StartGame()
  {
    gameStart = true;
  }

  public void ResetGame()
  {
    gameStart = false;
  }
}
