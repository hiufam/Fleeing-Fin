using System.Linq;
using UnityEngine;

public class Slug : Projectile
{
  [Header("Particles")]
  [SerializeField] private ParticleSystem projectileShrapnelParticle;
  
  [Header("SFX")]
  [SerializeField] private AudioClip impactSoundClip; 

  public override ProjectileType Type => ProjectileType.Slug;

  private EnemyType[] eTypes = { EnemyType.Rocket, EnemyType.Seeker, EnemyType.Sweeper }; 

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

    if (collidedGameObj.TryGetComponent(out HealthComponent healthComponent) && collidedGameObj.activeSelf)
    {
      if (gameObject.activeSelf)
        pool.Release(this);

      healthComponent.AffectHealth(-damage);

      if (collidedGameObj.TryGetComponent(out IEnemy enemy) && eTypes.Contains(enemy.EType))
      {
        SoundFXManager.instance.PlaySoundFXClip(impactSoundClip, transform, 
          pitch: new(1, 3f),
          volModifer: 0.5f
        );
      }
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