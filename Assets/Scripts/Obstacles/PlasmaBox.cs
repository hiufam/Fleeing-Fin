using UnityEngine;

public class PlasmaBox : MonoBehaviour
{
  [SerializeField] private GameObject explosionParticles;
  [SerializeField] private ParticleSystem smokeTrailingParticles;
  [SerializeField] private FakeShadow fakeShadow;

  
  public bool isDisabled = false;
  public float despawnTimeAfterDisabled = 2f;

  private Rigidbody2D rigidbody2D;
  private HealthComponent healthComponent;
  private DamageFlash damageFlash;
  private GameObject explosionParticlesInstance;
  private ParticleSystem smokeTrailingParticlesInstance;

  private float despawnTimer = 0f;

  void Awake()
  {
    healthComponent = GetComponent<HealthComponent>();
    damageFlash = GetComponent<DamageFlash>();
    rigidbody2D = GetComponent<Rigidbody2D>();

    healthComponent.OnNoHealth += () =>
    {
      Disable();
      SpawnExplosionParticles();
      SpawnSmokeTrailingParticles();
    };
    healthComponent.OnLoseHealth = (source) =>
    {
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
      Destroy(gameObject);
    }

    fakeShadow.UpdateShadowLocation();
  }

  public void Disable()
  {
    isDisabled = true;
    GetComponent<Collider2D>().enabled = false;

    rigidbody2D.bodyType = RigidbodyType2D.Dynamic;
    rigidbody2D.AddForce(new Vector2(Random.Range(-200, 200), Random.Range(100, 500)));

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
