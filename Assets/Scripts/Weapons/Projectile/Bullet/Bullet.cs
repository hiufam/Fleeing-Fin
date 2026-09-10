using UnityEngine;
using UnityEngine.InputSystem.LowLevel;

public class Bullet : Projectile
{
  public bool dealDamage = false;

  public override ProjectileType Type => ProjectileType.Bullet;

  private Collider2D col;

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

    if (collidedGameObj.TryGetComponent(out HealthComponent healthComponent) && collidedGameObj.activeSelf)
      healthComponent.AffectHealth(-damage);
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