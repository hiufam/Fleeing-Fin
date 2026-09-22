using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;

public class Bullet : Projectile
{
  [Header("Attributes")]
  public bool dealDamage = false;

  [Header("SFX")]
  public AudioClip[] impactSoundClips; 
  public AudioClip innerImpactSoundClips; 

  public override ProjectileType Type => ProjectileType.Bullet;

  private Collider2D col;
  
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

    if (collidedGameObj.TryGetComponent(out HealthComponent healthComponent) && collidedGameObj.activeSelf)
    {
      if (gameObject.activeSelf)
        pool.Release(this);

      healthComponent.AffectHealth(-damage);
      
      if (collidedGameObj.TryGetComponent(out IEnemy enemy) && eTypes.Contains(enemy.EType))
      {
        SoundFXManager.instance.PlaySoundFXClipMixture(impactSoundClips, transform, 
          pitch: new(1, 1.2f),
          volModifer: 0.5f
        );
      }
    }
  }

  public void ToggleDamageBox(bool toggle = true)
  {
    if (toggle)
    {
      dealDamage = true;
      col.enabled = true;
    }
    else
    {
      dealDamage = false;
      col.enabled = false;    
    }
  }
}