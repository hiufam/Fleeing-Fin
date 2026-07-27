using UnityEngine;

public class GameManager : MonoBehaviour
{
  public int difficulty = 0;
  public bool gameStart = false;

  [Header("Difficulty")]
  public ChunkDifficulty[] chunkDifficulties;

  [Header("Managers")]
  public ChunkObjectsManagerScriptable chunkObjectsManager;
  public NPCManagerScriptable NPCManager;
  public ChunkSpritesManagerScriptable chunkSpritesManager;
  public CustomChunkScriptable customChunkScriptable;

  private int mCoin = 0;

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

  public void ChangeCoinCount(int change)
  {
    mCoin += change;
  }

  public int GetCoinCount()
  {
    return mCoin;
  }
}
