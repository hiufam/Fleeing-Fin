using UnityEngine;
using UnityEngine.Pool;

public enum ProjectileType
{
  Bullet,
  Slug
}

public abstract class Projectile : MonoBehaviour
{
  public GameObject origin;
  public float projectileLifeTime = 6f;
  public float speed = 20f;
  public float damage = 1f;
  public Vector2 direction = Vector2.right;
  public ObjectPool<Projectile> pool;
  public abstract ProjectileType Type { get; } 

  private float projectileLifeTimeTimer = 0f;

  protected abstract void OnUpdate();
  protected abstract void OnFixedUpdate();

  void OnEnable()
  {
    projectileLifeTimeTimer = 0;
  }

  void Update()
  {
    projectileLifeTimeTimer += Time.deltaTime;

    if (projectileLifeTimeTimer >= projectileLifeTime && gameObject.activeSelf)
    {
      // Destroy(gameObject);
      pool.Release(this);
    }

    OnUpdate();
  }

  void FixedUpdate()
  {
    transform.position = speed * Time.deltaTime * direction + (Vector2)transform.position;

    OnFixedUpdate();
  }
}