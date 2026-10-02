using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Pool;

[Serializable]
public struct ChallengeDifficulty
{
  public bool sideRockets;
  public float obstaclesSpawnChance;

  [Range(1, 100)] 
  [Tooltip("DO NOT set it to above 90.")]
  public float overrideObjectsDensityScale;
  public ObjectType[] obstacles;
}

public class ChallengeManager : MonoBehaviour, IObserver
{
  [Header("Attributes")]
  public bool running = false;

  [Header("Challenge Chunk")]
  public int challengeZoneSize = 10;
  public float generateTimer = 1f;
  public bool allowChallenge = false;
  public bool allowObstacles = false;
  public bool challengeCompleted = true;
  public bool isDoingChallenge = false;
  public int2 currentChallengeChunkIndicesRange = int2.zero;
  public ChallengeDifficulty difficulty;

  [Header("Challenge Attributes")]
  public float challengeTime = 10f;
  public float timeBetweenChanllengeItems = 1f;
  public ChallengeArea challengeArea;
  public ChallengeSetScriptable[] challengeSets;
  public ChallengeScriptable[] challenges;

  [Header("Other")]
  public EnemeyObjectPool enemeyObjectPool;

  [Header("Debug")]
  public float generateTimerDebug;

  private bool gameStart = false;
  private int challengeZoneYLocalMaxStartIndex;
  private int challengeZoneYStartIndex;
  private int lastestChallengeCompleted = 0; // for safe gate

  private int2 playerAbsoluteChunkInduces;
  private TerrainView terrainView;
  private GameManager gameManager;
  private RocketsSpawnerManager rocketsSpawnerManager;

  private List<ChallengeItem> challengeItems = new();
  private Coroutine challengeClockInstance;
  private Coroutine challangeGenerationTimerInstance;


  private static ChallengeManager instance;
  
  public static ChallengeManager Instance
  {
    get
    {
      if (instance == null)
      {
        instance = FindAnyObjectByType<ChallengeManager>();

        if (instance == null)
        {
          GameObject go = new GameObject(typeof(ChallengeManager).Name);
          instance = go.AddComponent<ChallengeManager>();
        }
      }
      return instance;
    }
  }

  private void Awake()
  {
    terrainView = TerrainView.Instance;
    rocketsSpawnerManager = RocketsSpawnerManager.Instance;
    gameManager = GameManager.Instance;
  }

  private void Start()
  {
    gameManager.Attach(this);

    terrainView.onAbsoluteIndicesChange += PlayerIndicesObserver;

    // Start from 1 because 0 index is reserved for safe zone
    challengeZoneYLocalMaxStartIndex = terrainView.saveZonePerChunks - challengeZoneSize - 1;
  }

  public void Halt()
  {
    Debug.Log("Challenge: Halted");

    running = false;

    if (challengeClockInstance != null) 
      StopCoroutine(challengeClockInstance);
    
    if (challangeGenerationTimerInstance != null) 
      StopCoroutine(challangeGenerationTimerInstance);

    EndChallenge();
  }

  public void Begin()
  {
    running = true;

    StartChallengeGenerator();
  }


  public void Reset()
  {
    lastestChallengeCompleted = 0; // for safe gate
    allowChallenge = true;
    challengeCompleted = true;
    isDoingChallenge = false;
  }

  public void Restart()
  {
    Debug.Log("Challenge: Restart");

    Reset();
    Begin();
  }
  public void PlayerIndicesObserver(int2 indices)
  {
    playerAbsoluteChunkInduces = indices;
    CheckChallenge(indices);
  }

  public void CheckChallenge(int2 indices)
  {
    int yIndex = indices.y;

    if (!isDoingChallenge &&
      yIndex > lastestChallengeCompleted &&
      yIndex >= currentChallengeChunkIndicesRange[0] &&
      yIndex <= currentChallengeChunkIndicesRange[1]
    ) StartChallenge();
  }

  public IEnumerator StartChallengeGenerateTimer()
  {
    if (!gameStart || !allowChallenge || !challengeCompleted || isDoingChallenge) 
      yield break;

    float elapsedTime = 0f;

    while (elapsedTime < generateTimer)
    {
      elapsedTime += Time.deltaTime;
      generateTimerDebug = elapsedTime;

      yield return null;
    }
    GenerateChallenge(playerAbsoluteChunkInduces.y);
  }

  public void StartChallengeGenerator()
  {
    challangeGenerationTimerInstance = StartCoroutine(StartChallengeGenerateTimer());
  }

  public void GenerateChallenge(int yIndex)
  {
    // Start with 1 because 0 is reserved for safe zone
    challengeZoneYStartIndex = UnityEngine.Random.Range(1, challengeZoneYLocalMaxStartIndex + 1);
    
    int nextChallengeChunkIndex = (yIndex / terrainView.saveZonePerChunks + 1) * terrainView.saveZonePerChunks;
    int nextChallengeStartIndex = nextChallengeChunkIndex + challengeZoneYStartIndex;

    currentChallengeChunkIndicesRange[0] = nextChallengeStartIndex;
    currentChallengeChunkIndicesRange[1] = nextChallengeStartIndex + challengeZoneSize - 1;

    UpdateDifficulty();
  
    Debug.Log(string.Format("Challenge: zone started at {0} and end at {1}", currentChallengeChunkIndicesRange[0], currentChallengeChunkIndicesRange[1]));
  }

  public void StartChallenge()
  {
    isDoingChallenge = true;

    challengeArea.EnableContainment();

    rocketsSpawnerManager.Reset();
    rocketsSpawnerManager.Halt();

    int challengeIndex = UnityEngine.Random.Range(0, challengeSets.Length);
    challengeClockInstance = StartCoroutine(ChallengeClock(challengeSets[challengeIndex]));
  }

  public void EndChallenge(bool generateNew = false)
  {
    isDoingChallenge = false;
    allowObstacles = false;
    allowChallenge = true;
    challengeCompleted = true;
    lastestChallengeCompleted = currentChallengeChunkIndicesRange[1];

    Debug.Log(string.Format("Challenge: Completed {0}", lastestChallengeCompleted));

    challengeArea.RemoveContainment();

    if (generateNew)
    {
      rocketsSpawnerManager.Begin();
      StartChallengeGenerator();
    }
  }

  private void UpdateDifficulty()
  {
    difficulty = gameManager.GetChallengeDifficulty();

    allowObstacles = UnityEngine.Random.value <= difficulty.obstaclesSpawnChance;
  }

  private void SpawnChallengeItems(ChallengeScriptable challenge)
  {
    float[] timeStamps = challenge.ChallengeItems.Select((item) => item.deplay).ToArray();
    int[] sortedIndex = Enumerable.Range(0, timeStamps.Length).ToArray();
    ChallengeItem[] items = challenge.ChallengeItems;

    Array.Sort(timeStamps, sortedIndex);

    Coroutine co = StartCoroutine(SpawnCoroutine(timeStamps, (index) =>
    {
      var item = items[sortedIndex[index]];

      switch (item.type)
      {
        case EnemyType.RocketLaunchPad:
          SpawnRocketLaunchPad(item);
          return;

        default:
          return;
      }
    }));
  }

  private IEnumerator SpawnCoroutine(float[] timeStamps, Action<int> onPassTimeStamp)
  {
    float elapsedTime = 0f;
    float finalTimeStamp = timeStamps.Last();
    
    int currentTimeStampIndex = 0;
    int lastIndex = timeStamps.Length - 1;

    while (elapsedTime < finalTimeStamp + 1f)
    {
      // iterate elapsedTime
      elapsedTime += Time.deltaTime;

      while (currentTimeStampIndex <= lastIndex && elapsedTime > timeStamps[currentTimeStampIndex])
      {
        onPassTimeStamp?.Invoke(currentTimeStampIndex);        
        currentTimeStampIndex++;
      }

      yield return null;
    }
  }

  private void SpawnRocketLaunchPad(ChallengeItem item)
  {
    ObjectPool<Enemy> enemyPool = enemeyObjectPool.pools.GetValueOrDefault(item.type);
    RocketLaunchPad go = (RocketLaunchPad)enemyPool.Get();

    go.homing = false;
    go.Init();

    go.transform.SetParent(challengeArea.transform);
    go.transform.localPosition = item.spawnPosition;

    go.SetDestination(item.movePositions[0], Vector2.down);
    go.enableAim = false;
    go.onDespawn = () => enemyPool.Release(go);
  }

  private ChallengeScriptable PickRandomChallenge()
  {
    int index = UnityEngine.Random.Range(0, challenges.Length);
    return challenges[index];
  }
  
  private void NullFirst(int?[] array, int target)
  {
    for (int i = 0; i < array.Length; i++)
    {
      if (array[i] == target)
      {
        array[i] = null;
        return;
      }
    }
  }

  private IEnumerator ChallengeClock(ChallengeSetScriptable challengeSet)
  {
    float elapsedTime = 0f;
    
    bool loop = challengeSet.loop;
    float setInterval = challengeSet.interval;
    float setTime = setInterval;
    int setIndex = 0;
    int setLength = challengeSet.challenges.Length;
    ChallengeScriptable[] setChallenges = challengeSet.challenges;
    
    int seeding = challengeSet.seeding;
    int seedingCount = seeding;
    int?[] seedIndices = new int?[seeding];

    for (int i = 0; i < seedIndices.Length; i++)
    {
      int insertionIndex = UnityEngine.Random.Range(0, setChallenges.Length);
      seedIndices[i] = insertionIndex;
    }

    while (elapsedTime < challengeTime)
    {
      // iterate elapsedTime
      elapsedTime += Time.deltaTime;
      setTime += Time.deltaTime;

      if (setTime > setInterval)
      {
        if (seedingCount > 0 && seedIndices.Contains(setIndex))
        {
          SpawnChallengeItems(PickRandomChallenge());
          NullFirst(seedIndices, setIndex);

          seedingCount--;

          setTime = 0f;
          continue;
        }

        if (setIndex < setLength)
        {
          SpawnChallengeItems(setChallenges[setIndex]);
        }
        
        if (loop)
        {
          // Re-seeding
          if (setIndex + 1 == setLength)
          {
            for (int i = 0; i < seedIndices.Length; i++)
            {
              int insertionIndex = UnityEngine.Random.Range(0, setChallenges.Length);
              seedIndices[i] = insertionIndex;
            }

            seedingCount = seeding;
          }

          setIndex = (setIndex + 1) % setLength;
        }
        else
        {
          setIndex += 1;
        }

        setTime = 0f;
      }

      yield return null;
    }

    EndChallenge(generateNew: true);
  }

  public void ObserserUpdate(IObserverableSubject subject)
  {
    GameManager gameManager = (GameManager)subject;
    gameStart = gameManager.gameStart;

    if (!gameStart && running) Halt();
    if (gameStart && !running) Restart();
  }
}
