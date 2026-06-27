using UnityEngine;

public class SpikeShield : Weapon
{
  public float usageDuration = 1f;
  public Transform rotationRef;
  public float spinSpeed = 40f;
  public float damage = 6f;
  public bool isEnabled = false;

  private float usageTimer = 0f;
  private SpriteRenderer spriteRenderer;
  private Collider2D collider2D;
  private HealthComponent healthComponent;

  protected override bool OnUse(Vector2 direction, GameObject origin)
  {
    if (isEnabled || usageTimer > 0) return false;
    
    usageTimer = usageDuration;
    Enable();

    return true;
  }

	protected override void OnStart()
  {
    spriteRenderer = GetComponent<SpriteRenderer>();
    collider2D = GetComponent<Collider2D>();
    healthComponent= GetComponent<HealthComponent>();

    healthComponent.OnNoHealth = () =>
    {
      Disable();
    };

    Disable();
  }

  public void Disable()
  {
    spriteRenderer.color = new Color(0, 0, 0, 0);
    collider2D.enabled = false;
    isEnabled = false;
    usageTimer = 0f;
  }

  public void Enable()
  {
    spriteRenderer.color = Color.white;
    collider2D.enabled = true;
    isEnabled = true;
    healthComponent.ResetHealth();
  }
 
  protected override void OnUpdate()
  {    
    if (spinSpeed != 0)
    {
      rotationRef.RotateAround(rotationRef.position, Vector3.forward, spinSpeed * Time.deltaTime);
    }

    if (usageTimer > 0)
    {
      usageTimer -= Time.deltaTime;
    }

    if (usageTimer <= 0 && isEnabled)
    {
      Disable(); 
    }
  }
  
  void Hit(GameObject gameObject)
  {
    GameObject collidedGameObj = gameObject;  
    if (collidedGameObj.TryGetComponent(out HealthComponent healthComponent))
    {
      healthComponent.AffectHealth(-damage);
      this.healthComponent.AffectHealth(-1);
    }
  }

  void OnCollisionEnter2D(Collision2D collision)
  {
    Hit(collision.gameObject);
  }

  void OnTriggerEnter2D(Collider2D collision)
  {
    Hit(collision.gameObject);
  }
}