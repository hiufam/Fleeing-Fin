using UnityEngine;

public class PlasmaBox : MonoBehaviour, ICleanable, IEnemy
{
  [Header("Particles")]
  [SerializeField] private ParticleSystem explosionParticles;
  [SerializeField] private ParticleSystem smokeTrailingParticles;
  [SerializeField] private ParticleSystem debrisParticles;

  [Header("SFX")]
  [SerializeField] private AudioClip explosionSoundClip;

  [Header("Misc")]
  [SerializeField] private FakeShadow fakeShadow;  
  public bool isDisabled = false;
  public float despawnTimeAfterDisabled = 2f;
  public Vector2 initLocalPosition;

  public EnemyType EType => EnemyType.Sweeper;

  private Rigidbody2D rb;
  private Collider2D cl;
  private HealthComponent healthComponent;
  private DamageFlash damageFlash;
  private SpriteRenderer spriteRenderer;
  private ParticleSystem explosionParticlesInstance;
  private ParticleSystem smokeTrailingParticlesInstance;
  private ParticleSystem debrisParticlesInstance;
  private Sweeper sweeper;

  private float despawnTimer = 0f;

  public System.Action onDespawn;

  void Awake()
  {
    healthComponent = GetComponent<HealthComponent>();
    damageFlash = GetComponent<DamageFlash>();
    rb = GetComponent<Rigidbody2D>();
    cl = GetComponent<Collider2D>();
    spriteRenderer = GetComponent<SpriteRenderer>();
    sweeper = GetComponentInParent<Sweeper>();

    healthComponent.OnNoHealth += Destruct;
    healthComponent.OnHealthLose = TakeDamage;
  }

  private void Start()
  {
    ObjectsCleaningManager.Instance.Register(this, gameObject);
  }

  void Update()
  {
    if (isDisabled)
    {
      despawnTimer += Time.deltaTime;
    }

    if (despawnTimer > despawnTimeAfterDisabled)
    {
      isDisabled = false;

      gameObject.SetActive(false);
      onDespawn?.Invoke();
    }

    fakeShadow.UpdateShadowLocation();
  }

  void OnEnable()
  {
    Init();
  }

  public float GetHealth()
  {
    return healthComponent.GetHealth();
  }

  public void SetHealth(float value)
  {
    healthComponent.SetHealth(value);
  }

  public void Init()
  {
    isDisabled = false;
    despawnTimer = 0f;

    cl.enabled = true;
    rb.bodyType = RigidbodyType2D.Static;
    spriteRenderer.color = Color.white;
    healthComponent.ResetHealth();
    damageFlash.ResetFlash();

    if (smokeTrailingParticlesInstance)
      Destroy(smokeTrailingParticlesInstance.gameObject);

    transform.SetParent(sweeper.gameObject.transform);
    transform.SetLocalPositionAndRotation(initLocalPosition, Quaternion.identity);
  }

  public void TakeDamage(GameObject damageSource)
  {
    if (!sweeper.gameObject.activeSelf) return;

    damageFlash.CallDamageFlash(); 
  }

  public void Destruct()
  {
    Disable();
    SpawnExplosionParticles();
    SpawnSmokeTrailingParticles();

    damageFlash.ResetFlash();

    SoundFXManager.instance.PlaySoundFXClip(explosionSoundClip, transform, 
      pitch: new(1, 1.2f)
    );
  }

  public void Disable()
  {
    isDisabled = true;

    cl.enabled = false;
    rb.bodyType = RigidbodyType2D.Dynamic;
    rb.gravityScale = 1.2f;
    spriteRenderer.color = Color.gray;
    rb.AddForce(new Vector2(Random.Range(-200, 200), Random.Range(100, 500)));
    healthComponent.SetHealth(0);

    transform.SetParent(null);
  }

  public void SpawnDebrisParticles()
  {
    debrisParticlesInstance = Instantiate(debrisParticles, transform.position, Quaternion.identity);
  }
  private void SpawnExplosionParticles()
  {
    explosionParticlesInstance = Instantiate(explosionParticles, transform.position, Quaternion.identity);
  }

  private void SpawnSmokeTrailingParticles()
  {
    smokeTrailingParticlesInstance = Instantiate(smokeTrailingParticles, transform.position, Quaternion.identity);
    smokeTrailingParticlesInstance.transform.SetParent(gameObject.transform);
  }

  public void RemoveSelf()
  {
    gameObject.SetActive(false);
  }
}
