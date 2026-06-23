using UnityEngine;

public class Slug : Projectile
{
  protected override void OnFixedUpdate()
  {
  }

  protected override void OnUpdate()
  {    
  }

  void OnTriggerEnter2D(Collider2D collision)
  {
    // Check if collider is different from origin layer
    GameObject collidedGameObj = collision.gameObject;
    if (collidedGameObj.layer != origin.layer)
    {
      Destroy(gameObject);

      if (collidedGameObj.TryGetComponent(out HealthComponent healthComponent))
      {
        healthComponent.AffectHealth(-damage);
      }
    }
  }
}