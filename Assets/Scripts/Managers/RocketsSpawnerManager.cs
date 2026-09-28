using System;
using UnityEngine;

[Serializable]
public struct RocketsSpawnerDifficulty
{
  public float duration;
  public float intervalBetweenRockets;
  public float intervalBetweenSpawners;
}

public class RocketsSpawnerManager : MonoBehaviour, IObserver
{
  [Header("Attributes")]
  public bool running = true;
  public float homingChance = 0.2f;

  [Header("Spawner Attributes")]
  public bool isSpawning = false;
  public float duration = 15f;
  public float intervalBetweenSpawners = 60f;
  public float intervalBetweenRockets = 1f;
  public RocketLaunchPadSpawner rocketLaunchPadSpawner;

  [Header("Debug")]
  public float spawnerEnableTimer = 0f;
  public float spawnerDurationTimer = 0f;
  private bool gameStart;
  private GameManager gameManager;

  private static RocketsSpawnerManager instance;
  
  public static RocketsSpawnerManager Instance
  {
    get
    {
      if (instance == null)
      {
        instance = FindAnyObjectByType<RocketsSpawnerManager>();

        if (instance == null)
        {
          GameObject go = new GameObject(typeof(RocketsSpawnerManager).Name);
          instance = go.AddComponent<RocketsSpawnerManager>();
        }
      }
      return instance;
    }
  }

  void Start()
  {
    gameManager = GameManager.Instance;   
    gameManager.Attach(this);
    
    UpdateDifficulty();
  }

  void Update()
  {
    if (!gameStart || !running) return;

    UpdateTimers();
  }

  public void Halt()
  {
    running = false;
  }

  public void Begin()
  {
    running = true;
  }

  public void Reset()
  {
    isSpawning = false;
    rocketLaunchPadSpawner.isSpawning = false;
    spawnerDurationTimer = 0f;
    spawnerEnableTimer = 0f;
  }

  public void Restart()
  {
    Reset();
    Begin(); 
  }

  private void UpdateTimers()
  {
    if (isSpawning)
    {
      spawnerDurationTimer += Time.deltaTime;

      if (spawnerDurationTimer > duration)
      {
        isSpawning = false;
        rocketLaunchPadSpawner.isSpawning = false;
    
        spawnerDurationTimer = 0f;
      }
 
      return;
    }

    spawnerEnableTimer += Time.deltaTime;

    if (spawnerEnableTimer > intervalBetweenSpawners)
    {
      UpdateDifficulty();

      isSpawning = true;
      rocketLaunchPadSpawner.isSpawning = true;
      spawnerEnableTimer = 0f;
    }
  }

  private void UpdateDifficulty()
  {
    RocketsSpawnerDifficulty difficulty = gameManager.GetRocketsSpawnerDifficulty();
    
    duration = difficulty.duration;
    intervalBetweenSpawners = difficulty.intervalBetweenSpawners;
    intervalBetweenRockets = difficulty.intervalBetweenRockets;

    rocketLaunchPadSpawner.spawnInterval = intervalBetweenRockets;
  }


  public void ObserserUpdate(IObserverableSubject subject)
  {
    GameManager gameManager = (GameManager)subject;
    gameStart = gameManager.gameStart;

    if ((!gameManager.gameStart || gameManager.gamePaused) && running)
    {
      Halt();
      return;
    } 
    
    if (!gameManager.gamePaused && gameManager.gameStart && !running)
    {
      Begin();
      return;
    }

    if (!gameManager.gameStart && !gameManager.gamePaused && !running)
    {
      Reset();
      return;
    }
  }
} 
