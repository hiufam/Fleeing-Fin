using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour, IObserverableSubject
{
  public int difficulty = 0;
  public int rocketsSpawnerDifficulty = 0;
  public bool gameStart = false;

  [Header("Difficulty")]
  public int difficultyIncreaseRate = 15;
  public int rocketsSpawnerDifficultyIncreaseRate = 30;
  public ChunkDifficulty[] chunkDifficulties;

  [Header("Stat Displays")]
  public HeartsCount heartsCount;

  [Header("Managers")]
  public ChunkObjectsManagerScriptable chunkObjectsManager;
  public NPCManagerScriptable NPCManager;
  public ChunkSpritesManagerScriptable chunkSpritesManager;
  public CustomChunksManagerScriptable customChunkManager;

  [Header("Misc")]
  public Transform rotationConstraint;

  private int mCoin = 0;
  private int mHealth = 0;
  private int currentCheckPointIndex = 0;
  private List<IObserver> observers = new List<IObserver>();
  private TerrainView terrainView;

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

  void Awake()
  {
    terrainView = GetComponent<TerrainView>();
  }

  public int GetDifficulty()
  {
    if (currentCheckPointIndex != terrainView.prevCheckPointIndex)
    {
      currentCheckPointIndex = terrainView.prevCheckPointIndex;
      difficulty = currentCheckPointIndex / difficultyIncreaseRate;
    }
    
    return difficulty;
  }

  public int GetRocketsSpawnerDifficulty()
  {
    if (currentCheckPointIndex != terrainView.prevCheckPointIndex)
    {
      currentCheckPointIndex = terrainView.prevCheckPointIndex;
      rocketsSpawnerDifficulty = currentCheckPointIndex / rocketsSpawnerDifficultyIncreaseRate;
    }
    
    return rocketsSpawnerDifficulty;
  }

  public void StartGame()
  {
    gameStart = true;
    Notify();
  }

  public void ResetGame()
  {
    gameStart = false;
    Notify();
  }

  public void ChangeCoinCount(int change)
  {
    mCoin += change;
  }

  public int GetCoinCount()
  {
    return mCoin;
  }

  public void SetHealth(int health)
  {
    heartsCount.textMesh.text = $"x{health}";
  }

  public void Attach(IObserver observer)
  {
    observers.Add(observer);
  }

  public void Detach(IObserver observer)
  {
    observers.Remove(observer);
  }
  public void Notify()
  {
    foreach (var observer in observers)
    {
      observer.ObserserUpdate(this);
    }
  }
}
