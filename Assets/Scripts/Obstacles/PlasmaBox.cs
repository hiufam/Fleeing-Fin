using TMPro;
using Unity.VisualScripting;
using UnityEditor.UI;
using UnityEngine;

public class PlasmaBox : MonoBehaviour
{
  [Header("Particles")]
  [SerializeField] private ParticleSystem explosionParticles;
  [SerializeField] private ParticleSystem smokeTrailingParticles;
  [SerializeField] private FakeShadow fakeShadow;

  
  public bool isDisabled = false;
  public float despawnTimeAfterDisabled = 2f;
  public Vector2 initLocalPosition;

  private Rigidbody2D rb;
  private Collider2D cl;
  private HealthComponent healthComponent;
  private DamageFlash damageFlash;
  private SpriteRenderer spriteRenderer;
  private ParticleSystem explosionParticlesInstance;
  private ParticleSystem smokeTrailingParticlesInstance;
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

    healthComponent.OnNoHealth += () =>
    {
      Disable();
      SpawnExplosionParticles();
      SpawnSmokeTrailingParticles();

      damageFlash.ResetFlash();
    };
    healthComponent.OnLoseHealth = (source) =>
    {
      if (!sweeper.gameObject.activeSelf) return;

      damageFlash.CallDamageFlash(); 
    };
  }

  void Update()
  {
    if (isDisabled)
    {
      despawnTimer += Time.deltaTime;
    }

    if (despawnTimer > despawnTimeAfterDisabled)
    {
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

  public void Disable()
  {
    isDisabled = true;

    cl.enabled = false;
    rb.bodyType = RigidbodyType2D.Dynamic;
    spriteRenderer.color = Color.gray;
    rb.AddForce(new Vector2(Random.Range(-200, 200), Random.Range(100, 500)));
    healthComponent.SetHealth(0);

    transform.SetParent(null);
  }

  private void SpawnExplosionParticles()
  {
    explosionParticlesInstance = Instantiate(explosionParticles, transform.position, Quaternion.identity);
  }

  private void SpawnSmokeTrailingParticles()
  {
    smokeTrailingParticlesInstance = Instantiate(smokeTrailingParticles, transform.position, Quaternion.identity);
    smokeTrailingParticlesInstance.transform.SetParent(gameObject.transform);

    float angle = Vector2.SignedAngle(smokeTrailingParticlesInstance.transform.right, Vector2.up);
    smokeTrailingParticlesInstance.transform.rotation = Quaternion.Euler(new Vector3(0, 0, angle));
  }
}
