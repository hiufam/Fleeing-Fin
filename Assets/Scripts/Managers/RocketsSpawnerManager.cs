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
  public bool isSpawning = false;
  public bool enable = true;
  public float duration = 15f;
  public float intervalBetweenSpawners = 60f;
  public float intervalBetweenRockets = 1f;
  public RocketLaunchPadSpawner rocketLaunchPadSpawner;

  [Header("Private")]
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
    if (!gameStart || !enable) return;

    UpdateTimers();
  }

  public void Disable()
  {
    enable = false;

    isSpawning = false;
    rocketLaunchPadSpawner.isSpawning = false;
    
    spawnerDurationTimer = 0f;
  }

  public void Enable()
  {
    enable = true;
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

        UpdateDifficulty();
      }
 
      return;
    }

    spawnerEnableTimer += Time.deltaTime;

    if (spawnerEnableTimer > intervalBetweenSpawners)
    {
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

    if (gameStart == false)
    {
      Disable();
    }
  }
} 
