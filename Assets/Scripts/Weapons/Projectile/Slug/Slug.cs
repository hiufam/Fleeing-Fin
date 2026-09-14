using UnityEngine;

public class Slug : Projectile
{
  [SerializeField] private ParticleSystem projectileShrapnelParticle;
  
  public override ProjectileType Type => ProjectileType.Slug;

  private ParticleSystem projectileShrapnelParticleInstance;

  protected override void OnFixedUpdate()
  {
  }

  protected override void OnUpdate()
  {
  }

  void OnTriggerEnter2D(Collider2D collision)
  {
    GameObject collidedGameObj = collision.gameObject;
    // Destroy(gameObject);
    
    if (gameObject.activeSelf)
      pool.Release(this);

    if (collidedGameObj.TryGetComponent(out HealthComponent healthComponent) && collidedGameObj.activeSelf)
    {
      healthComponent.AffectHealth(-damage);
    }

    SpawnSharpnelParticles();
  }

  // Particles
  // Source: https://www.youtube.com/watch?v=0HKSvT2gcuk
  private void SpawnSharpnelParticles()
  {
    Quaternion spawnRotation = Quaternion.FromToRotation(Vector2.right, direction * -1);
    projectileShrapnelParticleInstance = Instantiate(projectileShrapnelParticle, transform.position, spawnRotation);
  }
}