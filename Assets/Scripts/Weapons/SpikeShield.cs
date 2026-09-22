using UnityEngine;
using UnityEngine.Animations;

public class SpikeShield : Weapon
{
  [Header("Object")]
  public float usageDuration = 1f;
  public float spinSpeed = 40f;
  public float damage = 6f;
  public bool isEnabled = false;

  private float usageTimer = 0f;
  private SpriteRenderer spriteRenderer;
  private Collider2D cl;
  private HealthComponent healthComponent;
  private RotationConstraint rotationConstraint;
  private Transform rotationRef;
  
  private GameManager gameManager;

  void Awake()
  {
    cl = GetComponent<Collider2D>();
    spriteRenderer = GetComponent<SpriteRenderer>();
    healthComponent= GetComponent<HealthComponent>();
    rotationConstraint = GetComponent<RotationConstraint>();

    gameManager = GameManager.Instance;

    rotationRef = gameManager.rotationConstraint;

    ConstraintSource constraintSource = new()
    {
      sourceTransform = rotationRef,
      weight = 1,
    };

    rotationConstraint.SetSource(0, constraintSource);

    healthComponent.OnNoHealth = () =>
    {
      Disable();
    };
  }

  protected override void OnRemove()
  {
    Disable();
  }

  protected override bool OnUse(Vector2 direction, GameObject origin)
  {
    if (isEnabled || usageTimer > 0) return false;
    
    Enable();

    return true;
  }

	protected override void OnStart()
  {
    Disable();
  }

  public void Disable()
  {
    spriteRenderer.color = new Color(0, 0, 0, 0);
    cl.enabled = false;
    isEnabled = false;
    usageTimer = 0f;
  }

  public void Enable()
  {
    spriteRenderer.color = Color.white;
    cl.enabled = true;
    isEnabled = true;
    usageTimer = 0f;
    healthComponent.ResetHealth();
  }
 
  protected override void OnUpdate()
  {
    if (!isEnabled) return;
    if (spinSpeed != 0)
    {
      rotationRef.RotateAround(rotationRef.position, Vector3.forward, spinSpeed * Time.deltaTime);
    }

    // usageTimer += Time.deltaTime;
    // if (usageTimer > usageDuration)
    // {
    //   Disable(); 
    // }
  }
  
  void Hit(GameObject gameObject)
  {
    GameObject collidedGameObj = gameObject;  
    if (collidedGameObj.TryGetComponent(out HealthComponent healthComponent))
    {
      healthComponent.AffectHealth(-damage, gameObject);
      this.healthComponent.AffectHealth(-1, this.gameObject);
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