using System;
using System.Collections;
using UnityEngine;

[Serializable]
public struct RocketDifficulty
{
  public float damage;
  public float speed;  
  public float attackTime;
}

// NOTE TO SELF: Add health component to this you stupid fuck
public class Rocket : Enemy, ICleanable
{
  [Header("Attribute")]
  public float damage = 1;

  [Header("Particles")]
  [SerializeField] private ParticleSystem explosionParticles;
  [SerializeField] private ParticleSystem debrisParticles;
  [SerializeField] private ParticleSystem trailsParticles;
  [SerializeField] private ParticleSystem electricSparkParticles;

  [Header("Object")]
  [SerializeField] private SpriteRenderer dischargeSprite;
  [SerializeField] private Animator animator;

  public float speed = 2f;
  public float lifeDuration = 2f;
  public bool IsActivate = false;
  public bool isJammed = false;
  public RocketLaunchPad rocketLaunchPad;
  public Vector2 direction = Vector2.right;
  public Action onDestruct;
  

  private float lifeTimer = 0f;
  private Vector2 trailLocalPos = new Vector2(-0.5f, 0);
  private Vector3 trailLocalRot = new Vector3(0, 0, 180);
  private RocketPool rocketPool;
  private Rigidbody2D rb;
  private ParticleSystem debrisParticlesInstance;
  private ParticleSystem explosionParticlesInstance;
  private ParticleSystem electricSparkParticlesInstance;

  
  public override EnemyType EType => EnemyType.Rocket;

  private void Awake()
  {
    rb = GetComponent<Rigidbody2D>();
  }

  private void Start()
  {
    rocketPool = EnemeyObjectPool.Instance.rocketPool;

    ObjectsCleaningManager.Instance.Register(this, gameObject);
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

    transform.position = (Vector2)transform.position + speed * Time.deltaTime * direction;
  }

  private void OnTriggerEnter2D(Collider2D collision)
  {
    if (collision.gameObject.layer == 0) return; // default layer
    Hit(collision.gameObject);
  }

  public void Activate(Vector2 direction)
  {
    IsActivate = true;
    rocketLaunchPad = null;
    this.direction = direction;
    transform.SetParent(null);

    animator.enabled = true;
    dischargeSprite.gameObject.SetActive(true);
    trailsParticles.Play();
  }

  public void Setup(RocketLaunchPad rocketLaunchPad)
  {
    this.rocketLaunchPad = rocketLaunchPad;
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

    rb.gravityScale = 0f;

    lifeTimer = 0f; 

    animator.enabled = false;
    transform.rotation = Quaternion.identity;
    dischargeSprite.gameObject.SetActive(false);

    trailsParticles.transform.SetParent(transform);
    trailsParticles.transform.localPosition = trailLocalPos;
    trailsParticles.Stop();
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

  private void Destruct()
  {
    if (!gameObject.activeSelf) return;

    transform.SetParent(null);
    IsActivate = false;
    rocketLaunchPad = null;

    onDestruct?.Invoke();
    SpawnExplosionParticles();
    SpawnDebisParticles();
  }

  private void Hit(GameObject gameObject)
  {
    if (gameObject.TryGetComponent(out HealthComponent healthComponent) && !isJammed)
    {
      healthComponent.AffectHealth(-damage, this.gameObject);
      Destruct();
    }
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
