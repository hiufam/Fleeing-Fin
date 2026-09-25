using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Pool;

public class Aquarium : MonoBehaviour
{
  [Header("Particles")]
  [SerializeField] private ParticleSystem explostionParticles;
  [SerializeField] private ParticleSystem smokeTrailingParticles;
  [SerializeField] private ParticleSystem waterParticles;
  
  [Header("SFX")]
  [SerializeField] private AudioClip debrisSoundClip;

  [Header("Object")]
  public Sprite defaultSprite;
  public Sprite damagedSprite;
  public SpriteRenderer backgroundSpriteRenderer;

  [Header("Misc")]
  public GameObject[] debris;
  public GameObject[] interiorObjects;
  public FakeShadow fakeShadow;
  public Transform[] guardPositionTransforms;

  private SpriteRenderer spriteRenderer;
  private SpriteRenderer shadowSpriteRenderer;
  private SimpleAnimator animator;
  private ParticleSystem waterParticlesInstance;
  private ParticleSystem[] smokeParticlesInstances;
  private Vector3 time2Scale = new Vector3(2, 2, 1);
  private Vector3[] debrisOrigins;
  private Vector3[] interiorObjectsOrigins;
  private Vector3[] guardPositions;
  private TerrainView terrainView;
  private ChunkObjectsPool penguinsPool;

  void Awake()
  {
    spriteRenderer = GetComponent<SpriteRenderer>();
    shadowSpriteRenderer = fakeShadow.GetComponent<SpriteRenderer>();
    animator = GetComponent<SimpleAnimator>();
  
  }

  private void Start()
  {
    terrainView = TerrainView.Instance;
    guardPositions = guardPositionTransforms.Select(t => t.transform.position).ToArray();

    debrisOrigins = debris.Select(o => o.transform.position).ToArray();
    interiorObjectsOrigins = interiorObjects.Select(o => o.transform.position).ToArray();
    smokeParticlesInstances = new ParticleSystem[debris.Length];
  }

  public void Reset()
  {
    penguinsPool = terrainView.chunkObjectsPools.GetValueOrDefault(ObjectType.NPC);

    for (int i = 0; i < debris.Length; i++)
    {
      var item = debris[i];
      item.SetActive(false);
      item.transform.position = debrisOrigins[i];
    }

    for (int i = 0; i < interiorObjects.Length; i++)
    {
      var item = interiorObjects[i];
      item.SetActive(true);

      item.transform.position = interiorObjectsOrigins[i];
      item.transform.rotation = Quaternion.identity;

      if(item.TryGetComponent(out Rigidbody2D itemRB)) {
        itemRB.linearVelocity = Vector3.zero; 
        itemRB.angularVelocity = 0;         
      }
    }

    spriteRenderer.sprite = defaultSprite;
    shadowSpriteRenderer.sprite = defaultSprite;
    spriteRenderer.color = Color.white;
    backgroundSpriteRenderer.enabled = true;

    foreach (Vector3 pos in guardPositions)
    {
      ChunkObject obj = penguinsPool.pool.Get();
      obj.transform.position = pos;
    }

    animator.Play();
  }

  public void Explode(GameObject go)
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

    EjectObject(go);

    SpawnWaterParticles();
    SpawnExplosionParticles(transform.position, time2Scale);
    SpawnExplosionParticles((Vector2)transform.position + Vector2.left);
    SpawnExplosionParticles((Vector2)transform.position + Vector2.right);
    
    SoundFXManager.instance.PlaySoundFXClip(debrisSoundClip, transform, 1f);
  }  

  private void EjectObject(GameObject go)
  {
    if (go.TryGetComponent(out Rigidbody2D rigidbody2D))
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
