using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public struct SeekerData
{
  public float speed;
}

public class Seeker : ChunkObject
{
  [SerializeField] private GameObject explosionParticles;
  [SerializeField] private ParticleSystem DebrisParticles;

  public float speed = 5f;
  public CircleCollider2D detectionRange;
  public CircleOutline detectionOutline;
  public Player player;
  
  // State Machine
  public StateContext stateContext;
  public SeekerIdleState idleState;
  public SeekerSeekingState seekingState;

  private Vector2 direction;
  private HealthComponent healthComponent;
  private DamageFlash damageFlash;
  private GameObject explosionParticlesInstance;
  private ParticleSystem debrisParticlesInstance;

  public override ObjectType Type => ObjectType.Seeker;
  public override Chunk Chunk {get; set;}

  // Start is called once before the first execution of Update after the MonoBehaviour is created
  void Awake()
  {
    // Create detection outline
    detectionOutline.center = transform.position;
    detectionOutline.radius = detectionRange.radius;
    detectionOutline.color = Color.yellow;
    detectionOutline.segmentsCount = 24;

    // Initialize states
    idleState = new SeekerIdleState(this);
    seekingState = new SeekerSeekingState(this);
    
    stateContext = new StateContext(idleState);

    // Components
    damageFlash = GetComponent<DamageFlash>();
    healthComponent = GetComponent<HealthComponent>();

    healthComponent.OnNoHealth = () =>
    {
      Destroy(gameObject);
      RemoveFromChunk();

      SpawnExplosionParticles();
      SpawnDebisParticles();
    };

    healthComponent.OnLoseHealth = (source) =>
    {
      damageFlash.CallDamageFlash(); 
    };
  }

  // Update is called once per frame
  void Update()
  {
    // If entity move to different CACHED chunk, update its chunk and itself
    int2 indices = TerrainView.Instance.GetPositionChunkIndices(transform.position);
    if (Chunk != null && (indices.x != Chunk.x || indices.y != Chunk.y))
    {
      ChunkCache chunkCache = TerrainView.Instance.FindCacheChunk(indices.x, indices.y, TerrainView.Instance.chunksCache);
      if (chunkCache == null) return;
      
      Chunk newChunk = chunkCache.chunk;
      
      Chunk.chunkObjects.Remove(this);
      newChunk.chunkObjects.Add(this);

      Chunk = newChunk;
    }
  }

  void FixedUpdate()
  {
    if (player)
    {
      direction = (player.transform.position - transform.position).normalized; 
      transform.position = (Vector2)transform.position + speed * Time.deltaTime * direction;
    }
  }

  public override object GetData()
  {
    SeekerData data = new()
    {
      speed = speed
    };

    return data;
  }

  public override void LoadData(object data)
  {
    SeekerData seekerData = (SeekerData)data;
    speed = seekerData.speed;
  }
  private void SpawnExplosionParticles()
  {
    explosionParticlesInstance = Instantiate(explosionParticles, transform.position, Quaternion.identity);
  }

  private void SpawnDebisParticles()
  {
    debrisParticlesInstance = Instantiate(DebrisParticles, transform.position, Quaternion.identity);
  }

  void OnTriggerEnter2D(Collider2D collision)
  {
  }
}
