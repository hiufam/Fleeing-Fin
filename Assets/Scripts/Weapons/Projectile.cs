using UnityEngine;

public abstract class Projectile : MonoBehaviour
{
  public float projectileLifeTime = 6f;
  public float speed = 20f;
  public Vector2 direction = Vector2.right;

  private float projectileLifeTimeTimer = 0f;

  protected abstract void OnUpdate();

  void Update()
  {
    projectileLifeTimeTimer += Time.deltaTime;

    if (projectileLifeTimeTimer >= projectileLifeTime)
    {
      Destroy(gameObject);
    }

    OnUpdate();
  }

  void FixedUpdate()
  {
    transform.position = speed * Time.deltaTime * direction + (Vector2)transform.position;
  }
}