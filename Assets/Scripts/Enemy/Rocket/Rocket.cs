using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEditor.Animations;
using UnityEngine;

[Serializable]
public struct RocketDifficulty
{
  public float damage;
  public float speed;  
  public float attackTime;
}

// NOTE TO SELF: Add health component to this you stupid fuck
public class Rocket : Enemy, ICleanable, IDestructable
{
  [Header("Attribute")]
  public float damage = 1;
  public bool homing = false;
  public float homingRotationConstraint = 1f;

  [Header("Particles")]
  [SerializeField] private ParticleSystem explosionParticles;
  [SerializeField] private ParticleSystem debrisParticles;
  [SerializeField] private ParticleSystem trailsParticles;
  [SerializeField] private ParticleSystem electricSparkParticles;

  [Header("SFX")]
  [SerializeField] private AudioClip explosionSoundClip;
  [SerializeField] private AudioSource turbineSoundSource;

  [Header("Sprites")]
  [SerializeField] private Sprite defaultSprite;
  [SerializeField] private Sprite homingSprite;

  [Header("Animators")]
  [SerializeField] private AnimatorController defaultAnimator;
  [SerializeField] private AnimatorController homingAnimator;

  [Header("Object")]
  [SerializeField] private SpriteRenderer dischargeSprite;
  [SerializeField] private DamageFlash damageFlash;
  [SerializeField] private Animator animator;
  [SerializeField] private SpriteRenderer spriteRenderer;

  public float speed = 2f;
  public float lifeDuration = 2f;
  public bool IsActivate = false;
  public bool isJammed = false;
  public RocketLaunchPad rocketLaunchPad;
  public Vector2 direction = Vector2.right;
  public Action onDestruct;
  

  private float lifeTimer = 0f;
  private GameObject homingTarget = null;
  private Vector2 trailLocalPos = new Vector2(-0.5f, 0);
  private Vector3 trailLocalRot = new Vector3(0, 0, 180);
  private RocketPool rocketPool;
  private Rigidbody2D rb;
  private HealthComponent healthComponent;
  private ParticleSystem debrisParticlesInstance;
  private ParticleSystem explosionParticlesInstance;
  private ParticleSystem electricSparkParticlesInstance;

  
  public override EnemyType EType => EnemyType.Rocket;

  private void Awake()
  {
    rb = GetComponent<Rigidbody2D>();
    healthComponent = GetComponent<HealthComponent>();
  }

  private void Start()
  {
    rocketPool = EnemeyObjectPool.Instance.rocketPool;

    ObjectsCleaningManager.Instance.Register(this, gameObject);

    healthComponent.OnNoHealth = Destruct;
    healthComponent.OnHealthLose = TakeDamage;
  }

  private void OnEnable()
  {
    Init();    
  }

  private void Update()
  {
    if (!IsActivate) return;

    lifeTimer += Time.deltaTime;
    if (lifeTimer > lifeDuration)
    {
      Destruct();
    }
  }

  private void FixedUpdate()
  {
    if (!IsActivate) return;

    if (homing && homingTarget)
    {
      Vector2 homingDirection = (homingTarget.transform.position - transform.position).normalized;
      
      float angle = Mathf.Atan2(homingDirection.y, homingDirection.x) * Mathf.Rad2Deg;
      Quaternion targetRotation = Quaternion.Euler(0, 0, angle);
      Quaternion currentRotation = Quaternion.Lerp(transform.rotation, targetRotation, Time.deltaTime * homingRotationConstraint);

      direction = currentRotation * Vector2.right;
      transform.rotation = currentRotation;
    }

    transform.position = (Vector2)transform.position + speed * Time.deltaTime * direction;
  }

  private void OnTriggerEnter2D(Collider2D collision)
  {
    if (collision.gameObject.layer == 0) return; // default layer
    Hit(collision.gameObject);
  }

  public void Activate(Vector2 direction, GameObject target = null)
  {
    IsActivate = true;
    rocketLaunchPad = null;

    this.direction = direction;
    if (homing) homingTarget = target;
    
    transform.SetParent(null);

    animator.enabled = true;
    dischargeSprite.gameObject.SetActive(true);
    trailsParticles.Play();
  
    turbineSoundSource.enabled = true;
    turbineSoundSource.pitch = UnityEngine.Random.Range(1, 1.2f);
  }

  public void Setup(RocketLaunchPad rocketLaunchPad)
  {
    this.rocketLaunchPad = rocketLaunchPad;
    
    if (homing)
    {
      spriteRenderer.sprite = homingSprite;
      animator.runtimeAnimatorController = homingAnimator;
    }
    else
    {
      spriteRenderer.sprite = defaultSprite;
      animator.runtimeAnimatorController = defaultAnimator;
    }

  }

  public void RemoveSelf()
  {
    if (!gameObject.activeSelf) return;
    rocketPool.pool.Release(this);
  }

  public void Jammed()
  {
    if (isJammed) return;

    IsActivate = false;
    isJammed = true;

    rb.gravityScale = 1f;
    rb.AddTorque(UnityEngine.Random.value > 0.5f ? 200f : -200f);

    dischargeSprite.gameObject.SetActive(false);
    trailsParticles.transform.SetParent(null);
    trailsParticles.Stop();

    SpawnElectricSparkParticles();
    StartCoroutine(DestructAfterJammed());
  }

  private void Init()
  {
    isJammed = false;
    IsActivate = false;
    homingTarget = null;

    rb.gravityScale = 0f;

    lifeTimer = 0f; 

    animator.enabled = false;
    animator.runtimeAnimatorController = null;

    transform.rotation = Quaternion.identity;
    dischargeSprite.gameObject.SetActive(false);

    trailsParticles.transform.SetParent(transform);
    trailsParticles.transform.SetLocalPositionAndRotation(trailLocalPos, Quaternion.Euler(0f, 0f, 180f));
    trailsParticles.Stop();

    healthComponent.ResetHealth();

    damageFlash.ResetFlash();

    turbineSoundSource.enabled = false;
  }

  private IEnumerator DestructAfterJammed(float delay = 1f)
  {
    float elapsedTime = 0f;

    while (elapsedTime < delay)
    {
      elapsedTime += Time.deltaTime;
      yield return null;
    }

    Destruct();
  }

  public void Destruct()
  {
    if (!gameObject.activeSelf) return;

    transform.SetParent(null);
    IsActivate = false;
    rocketLaunchPad = null;
    homing = false;

    onDestruct?.Invoke();
    SpawnExplosionParticles();
    SpawnDebisParticles();

    damageFlash.ResetFlash();

    SoundFXManager.instance.PlaySoundFXClip(explosionSoundClip, transform, 
      pitch: new(1, 1.2f)
    );

    turbineSoundSource.enabled = false;
  }

  private void Hit(GameObject gameObject)
  {
    if (gameObject.TryGetComponent(out HealthComponent healthComponent) && !isJammed)
    {
      healthComponent.AffectHealth(-damage, this.gameObject);
      Destruct();
    }
  }

  private void TakeDamage(GameObject damageSource)
  {
    if (gameObject.activeSelf)
      damageFlash.CallDamageFlash();
  }

  private void SpawnExplosionParticles()
  {
    explosionParticlesInstance = Instantiate(explosionParticles, transform.position, Quaternion.identity);
  }

  private void SpawnDebisParticles()
  {
    debrisParticlesInstance = Instantiate(debrisParticles, transform.position, Quaternion.identity);
  }

  private void SpawnElectricSparkParticles()
  {
    electricSparkParticlesInstance = Instantiate(electricSparkParticles, transform.position, Quaternion.identity);
  }
} 
