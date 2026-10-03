using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;

public class Bullet : Projectile
{
  [Header("Attributes")]
  public float dealMoreDamage = 0f;

  [Header("SFX")]
  public AudioClip[] impactSoundClips; 
  public AudioClip innerImpactSoundClips; 

  [Header("Particles")]
  [SerializeField] private ParticleSystem projectileShrapnelParticle;

  public override ProjectileType Type => ProjectileType.Bullet;

  private Collider2D col;
  private ParticleSystem projectileShrapnelParticleInstance;

  private EnemyType[] eTypes = { EnemyType.Rocket, EnemyType.Seeker, EnemyType.Sweeper }; 

  private void Awake()
  {
    col = GetComponent<Collider2D>();
  }

  protected override void OnFixedUpdate()
  {
  }

  protected override void OnUpdate()
  {    
  }
  

  private void OnTriggerEnter2D(Collider2D collision)
  {
    GameObject collidedGameObj = collision.gameObject;

    if (gameObject.activeSelf)
      pool.Release(this);

    // NPC
    if (collidedGameObj.layer == 8 && collidedGameObj.TryGetComponent(out Penguin penguin))
    {
      penguin.Knockback(direction, fromBullet: true);
      penguin.Destruct();

      SpawnSharpnelParticles();

      return;
    }

    if (collidedGameObj.TryGetComponent(out HealthComponent healthComponent) && collidedGameObj.activeSelf)
    {
      healthComponent.AffectHealth(-damage - dealMoreDamage);

      SpawnSharpnelParticles();

      if (collidedGameObj.TryGetComponent(out IEnemy enemy) && eTypes.Contains(enemy.EType))
      {
        SoundFXManager.instance.PlaySoundFXClipMixture(impactSoundClips, transform, 
          pitch: new(1, 1.2f),
          volModifer: 0.5f
        );
      }

      return;
    }
  }

  public void ToggleDamageBox(bool toggle = true)
  {
    if (toggle)
    {
      dealMoreDamage = 0.5f;
      // col.enabled = true;
    }
    else
    {
      dealMoreDamage = 0f;
      // col.enabled = false;    
    }
  }

  private void SpawnSharpnelParticles()
  {
    // Quaternion spawnRotation = Quaternion.FromToRotation(Vector2.right, direction);
    projectileShrapnelParticleInstance = Instantiate(projectileShrapnelParticle, transform.position, Quaternion.identity);
  }
}