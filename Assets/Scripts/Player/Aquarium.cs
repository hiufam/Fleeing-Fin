using System.Linq;
using UnityEngine;
using UnityEngine.Animations;

public class Aquarium : MonoBehaviour
{
  [Header("Particles")]
  [SerializeField] private ParticleSystem explostionParticles;
  [SerializeField] private ParticleSystem smokeTrailingParticles;
  [SerializeField] private ParticleSystem waterParticles;
  
  [Header("Object")]
  public Shockwave shockwave;
  public Sprite damagedSprite;
  public SpriteRenderer backgroundSpriteRenderer;

  [Header("Misc")]
  public GameObject[] debris;
  public FakeShadow fakeShadow;

  private SpriteRenderer spriteRenderer;
  private SpriteRenderer shadowSpriteRenderer;
  private SimpleAnimator animator;
  private ParticleSystem waterParticlesInstance;
  private ParticleSystem[] smokeParticlesInstances;
  private Vector3 time2Scale = new Vector3(2, 2, 1);
  private Vector3[] debrisOrigins;
  private TerrainView terrainView;


  void Awake()
  {
    terrainView = TerrainView.Instance;

    spriteRenderer = GetComponent<SpriteRenderer>();
    shadowSpriteRenderer = fakeShadow.GetComponent<SpriteRenderer>();
    animator = GetComponent<SimpleAnimator>();
  
    debrisOrigins = debris.Select(o => o.transform.position).ToArray();
    smokeParticlesInstances = new ParticleSystem[debris.Length];
  }

  public void Reset()
  {
    for (int i = 0; i < debris.Length; i++)
    {
      var item = debris[i];
      item.SetActive(false);
      item.transform.position = debrisOrigins[i];
    }
  }

  public void Explode(Player player)
  {
    foreach (var item in debris)
    {
      item.SetActive(true);
      SpawnSmokeTrailingParticles(item.transform);
    }

    spriteRenderer.sprite = damagedSprite;
    shadowSpriteRenderer.sprite = damagedSprite;
    spriteRenderer.color = Color.gray;
    backgroundSpriteRenderer.enabled = false;
    animator.Stop();

    EjectPlayer(player);

    SpawnWaterParticles();
    SpawnExplosionParticles(transform.position, time2Scale);
    SpawnExplosionParticles((Vector2)transform.position + Vector2.left);
    SpawnExplosionParticles((Vector2)transform.position + Vector2.right);
    
    shockwave.CallShockWave();
  }  

  private void EjectPlayer(Player player)
  {
    if (player.TryGetComponent(out Rigidbody2D rigidbody2D))
    {
      rigidbody2D.simulated = true;
      rigidbody2D.AddForce(Vector2.up * 1000f);
    }
  }

  private void SpawnExplosionParticles(Vector2 pos, Vector3? scale = null)
  {
    ParticleSystem explosionParticle = Instantiate(explostionParticles, pos, Quaternion.identity);
    if (scale != null)
      explosionParticle.transform.localScale = scale.Value;
  }

  private void SpawnWaterParticles()
  {
    waterParticlesInstance = Instantiate(waterParticles, transform.position, Quaternion.identity);
  }

  private void SpawnSmokeTrailingParticles(Transform parent)
  {
    ParticleSystem instance = Instantiate(smokeTrailingParticles, parent.position, Quaternion.identity);
    instance.transform.SetParent(parent);
    smokeParticlesInstances.Append(instance);
  }
}
