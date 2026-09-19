using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class EnemeyObjectPool : MonoBehaviour
{
  [SerializeField] private Enemy launchPadPrefab;
  [SerializeField] private Enemy rocketPrefab;

  public RocketLaunchPadPool rocketLaunchPadPool;
  public RocketPool rocketPool;
  public Dictionary<EnemyType, ObjectPool<Enemy>> pools = new();

  private static EnemeyObjectPool instance;
  
  public static EnemeyObjectPool Instance
  {
    get
    {
      if (instance == null)
      {
        instance = FindAnyObjectByType<EnemeyObjectPool>();

        if (instance == null)
        {
          GameObject go = new GameObject(typeof(EnemeyObjectPool).Name);
          instance = go.AddComponent<EnemeyObjectPool>();
        }
      }
      return instance;
    }
  }

  void Awake()
  {
    rocketLaunchPadPool = new(launchPadPrefab);
    rocketPool = new(rocketPrefab);

    pools.Add(launchPadPrefab.EType, rocketLaunchPadPool.pool);
    pools.Add(rocketPrefab.EType, rocketPool.pool);
  }
}
