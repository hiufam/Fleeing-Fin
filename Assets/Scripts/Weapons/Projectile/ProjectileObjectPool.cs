using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class ProjectileObjectPool : MonoBehaviour
{
  [SerializeField] private Projectile bulletPrefab;
  [SerializeField] private Projectile slugPrefab;

  public BulletPool bulletPool;
  public SlugPool slugPool;
  public Dictionary<ProjectileType, ObjectPool<Projectile>> pools = new();

  private static ProjectileObjectPool instance;
  
  public static ProjectileObjectPool Instance
  {
    get
    {
      if (instance == null)
      {
        instance = FindAnyObjectByType<ProjectileObjectPool>();

        if (instance == null)
        {
          GameObject go = new GameObject(typeof(ProjectileObjectPool).Name);
          instance = go.AddComponent<ProjectileObjectPool>();
        }
      }
      return instance;
    }
  }

  void Awake()
  {
    bulletPool = new(bulletPrefab);
    slugPool = new(slugPrefab);

    pools.Add(bulletPrefab.Type, bulletPool.pool);
    pools.Add(slugPrefab.Type, slugPool.pool);
  }
}
