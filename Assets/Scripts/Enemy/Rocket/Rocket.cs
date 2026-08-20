using System;
using UnityEngine;

[Serializable]
public struct RocketDifficulty
{
  public float damage;
  public float speed;  
  public float attackTime;
}


public class Rocket : Enemy, ICleanable
{
  [Header("Attribute")]
  public float damage = 1;

  [Header("Particles")]
  [SerializeField] private ParticleSystem explosionParticles;
  [SerializeField] private ParticleSystem debrisParticles;
  [SerializeField] private ParticleSystem trailsParticles;

  [Header("Object")]
  [SerializeField] private SpriteRenderer dischargeSprite;
  [SerializeField] private Animator animator;

  public float speed = 2f;
  public float lifeDuration = 2f;
  public bool IsActivate = false;
  public RocketLaunchPad rocketLaunchPad;
  public Vector2 direction = Vector2.right;
  public Action onDestruct;
  

  private float lifeTimer = 0f;
  private RocketPool rocketPool;
  private ParticleSystem debrisParticlesInstance;
  private ParticleSystem explosionParticlesInstance;

  
  public override EnemyType Type => EnemyType.Rocket;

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
    Destruct();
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

  private void Init()
  {
    IsActivate = false;

    lifeTimer = 0f; 

    animator.enabled = false;
    transform.rotation = Quaternion.identity;
    dischargeSprite.gameObject.SetActive(false);
    trailsParticles.Stop();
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
    if (gameObject.TryGetComponent(out HealthComponent healthComponent))
    {
      healthComponent.AffectHealth(-damage, this.gameObject);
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
} 
