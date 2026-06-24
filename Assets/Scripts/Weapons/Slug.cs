using UnityEngine;

public class Slug : Projectile
{
  [SerializeField] private ParticleSystem projectileShrapnelParticle;
  
  private ParticleSystem projectileShrapnelParticleInstance;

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

      SpawnSharpnelParticles();
    }
  }

  // Particles
  // Source: https://www.youtube.com/watch?v=0HKSvT2gcuk
  private void SpawnSharpnelParticles()
  {
    Quaternion spawnRotation = Quaternion.FromToRotation(Vector2.right, direction * -1);
    projectileShrapnelParticleInstance = Instantiate(projectileShrapnelParticle, transform.position, spawnRotation);
  }
}