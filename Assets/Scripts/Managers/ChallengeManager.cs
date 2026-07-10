using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Pool;

public class ChallengeManager : MonoBehaviour
{
  [Header("Challenge Chunk")]
  public int challengeZoneSize = 10;
  public float challengeInterval = 1f;
  public bool allowChallenge = false;
  public bool challengeCompleted = true;
  public bool isDoingChallenge = false;
  public int2 currentChallengeChunkIndicesRange = int2.zero;

  [Header("Challenge Attributes")]
  public float challengeTime = 10f;
  public ChallengeArea challengeArea;
  public ChallengeScriptable[] challenges;

  [Header("Other")]
  public EnemeyObjectPool enemeyObjectPool;

  private int challengeZoneYLocalMaxStartIndex;
  private int challengeZoneYStartIndex;
  private int lastestChallengeCompleted = 0; // for safe gate
  private float challengeGenerateTimer = 0f;
  private TerrainView terrainView;

  private List<ChallengeItem> challengeItems = new();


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

  void Start()
  {
    terrainView = TerrainView.Instance;

    // Start from 1 because 0 index is reserved for safe zone
    challengeZoneYLocalMaxStartIndex = terrainView.saveZonePerChunks - challengeZoneSize - 1;
  }

  public void CheckChallenge(int yIndex)
  {
    if (!isDoingChallenge &&
      yIndex > lastestChallengeCompleted &&
      yIndex >= currentChallengeChunkIndicesRange[0] &&
      yIndex <= currentChallengeChunkIndicesRange[1])
      StartChallenge();
  }

  public void UpdateChallengeGenerateTimer(int yIndex)
  {
    if (!allowChallenge || !challengeCompleted || isDoingChallenge) 
      return;

    challengeGenerateTimer += Time.deltaTime;

    if (challengeGenerateTimer > challengeInterval)
      GenerateChallenge(yIndex);
  }

  public void GenerateChallenge(int yIndex)
  {
    allowChallenge = false;
    challengeCompleted = false;
    challengeGenerateTimer = 0f;

    // Start with 1 because 0 is reserved for safe zone
    challengeZoneYStartIndex = UnityEngine.Random.Range(1, challengeZoneYLocalMaxStartIndex + 1);
    
    int nextChallengeChunkIndex = (yIndex / terrainView.saveZonePerChunks + 1) * terrainView.saveZonePerChunks;
    int nextChallengeStartIndex = nextChallengeChunkIndex + challengeZoneYStartIndex;

    currentChallengeChunkIndicesRange[0] = nextChallengeStartIndex;
    currentChallengeChunkIndicesRange[1] = nextChallengeStartIndex + challengeZoneSize - 1;
  
    Debug.Log(string.Format("Challenge start at: {0} and {1}", currentChallengeChunkIndicesRange[0], currentChallengeChunkIndicesRange[1]));
  }

  public void StartChallenge()
  {
    isDoingChallenge = true;

    challengeArea.EnableContainment();

    SpawnChallengeItems(challenges[0]);
    StartCoroutine(ChallengeClock());
  }

  public void EndChallenge()
  {
    isDoingChallenge = false;
    allowChallenge = true;
    challengeCompleted = true;
    lastestChallengeCompleted = currentChallengeChunkIndicesRange[1];

    Debug.Log(string.Format("Challenge Completed: {0}", lastestChallengeCompleted));

    challengeArea.RemoveContainment();
  }

  private void SpawnChallengeItems(ChallengeScriptable challenge)
  {
    challenge.ChallengeItems.ForEach((item) =>
    {
      switch (item.type)
      {
        case EnemyType.RocketLaunchPad:
          SpawnRocketLaunchPad(item);
          return;

        default:
          return;
      }
    });
  }

  private void SpawnRocketLaunchPad(ChallengeItem item)
  {
    ObjectPool<Enemy> enemyPool = enemeyObjectPool.pools.GetValueOrDefault(item.type);
    RocketLaunchPad go = (RocketLaunchPad)enemyPool.Get();

    go.transform.SetParent(challengeArea.transform);
    go.transform.localPosition = item.spawnPosition;

    go.SetDestination(item.movePositions[0], Vector2.down);
    go.enableAim = false;
    go.onDespawn = () =>
    {
      enemyPool.Release(go);
    };
  }

  
  private IEnumerator ChallengeClock()
  {
    float elapsedTime = 0f;

    while (elapsedTime < challengeTime)
    {
      // iterate elapsedTime
      elapsedTime += Time.deltaTime;
      yield return null;
    }

    EndChallenge();
  }
}
