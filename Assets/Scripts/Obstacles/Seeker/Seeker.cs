using System;
using System.Collections.Generic;
using TMPro;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;

[Serializable]
public struct SeekerDifficulty
{
  public float speed;
}

public struct SeekerData
{
  public float speed;
}

public class Seeker : ChunkObject, IEnemy
{
  [Header("Particles")]
  [SerializeField] private ParticleSystem explosionParticles;
  [SerializeField] private ParticleSystem smokeTrailingParticles;
  [SerializeField] private ParticleSystem debrisParticles;
  [SerializeField] private ParticleSystem electricSparkParticles;

  [Header("SFX")]
  [SerializeField] private AudioClip explosionSoundClip;
  [SerializeField] private AudioClip attackSoundClip;
  [SerializeField] private AudioClip shortCircuitSoundClip;
  [SerializeField] private AudioSource beepSoundSource;

  [Header("Object")]  
  [SerializeField] private SeekerElectricWave seekerElectricWave;

  public float speed = 5f;
  public float damage = 1f;
  public float attackCountDown = 3f;
  public float despawnTimeAfterDisabled = 2f;

  public CircleCollider2D detectionRange;
  public CircleOutline detectionOutline;
  public Player player;
  public DamageFlash damageFlash;
  public TimerFlash timerFlash;

  // State Machine
  public StateContext stateContext;
  public SeekerIdleState idleState;
  public SeekerSeekingState seekingState;

  public override ObjectType Type => ObjectType.Seeker;
  public EnemyType EType => EnemyType.Seeker;

  [Header("Debugging")]
  public bool enableEnableChunkObjectDebugger = false;
  public TextMeshPro healthText;
  public TextMeshPro idText;
  public TextMeshPro attackTimeText;
  public TextMeshPro despawningText;

  private Vector2 direction;
  private HealthComponent healthComponent;
  private ParticleSystem explosionParticlesInstance;
  private ParticleSystem debrisParticlesInstance;
  private ParticleSystem smokeTrailingParticlesInstance;
  private ParticleSystem electricSparkParticlesInstance;

  private GameManager gameManager;

  private Rigidbody2D rb;
  private SpriteRenderer spriteRenderer;
  private float attackCountDownTimer = 0f;
  private float despawnTimer = 0f;
  private bool hasAttacked = false;

  #region Data Fetching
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

  public override void LoadInitData(object data)
  {
  }
  #endregion

  #region Object Creation
  // Start is called once before the first execution of Update after the MonoBehaviour is created
  private void Awake()
  {
    gameManager = GameManager.Instance;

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
    timerFlash = GetComponent<TimerFlash>();
    healthComponent = GetComponent<HealthComponent>();
    rb = GetComponent<Rigidbody2D>();
    spriteRenderer = GetComponent<SpriteRenderer>();

    healthComponent.OnNoHealth = Destruct;
    healthComponent.OnHealthLose = Hit;
  }

  private void Start()
  {
    StartChunkObject();
  }

  private void OnEnable()
  {
    EnableChunkObject();
  }

  private void OnDisable()
  {
    DisableChunkObject();
  }

  // Update is called once per frame
  void Update()
  {
    UpdateChunkPosition();
    UpdateDespawnTimer();

    if (enableEnableChunkObjectDebugger)
    {
      healthText.text = healthComponent.GetHealth().ToString();
      attackTimeText.text = (attackCountDown - attackCountDownTimer).ToString();
      idText.text = gameObject.GetEntityId().ToString(); 
      despawningText.text = despawnTimer > 0 ? "Despawning: True" : "Despawning: False";
    }
  }

  void FixedUpdate()
  {
    if (player && !hasAttacked)
    {
      Attack(player.gameObject);
    }
  }
  #endregion

  #region Overridens
  public override void EnableChunkObject()
  {
    base.EnableChunkObject();

    UpdateDifficulty();
 
    despawnTimer = 0f;

    rb.bodyType = RigidbodyType2D.Static;
    healthComponent.ResetHealth();
    spriteRenderer.color = Color.white;
    damageFlash.ResetFlash();
    timerFlash.ResetFlash();

    if (smokeTrailingParticlesInstance)
      Destroy(smokeTrailingParticlesInstance.gameObject);

    detectionOutline.gameObject.SetActive(true);

    transform.rotation = Quaternion.identity;
    
    ResetAttack();
  }

  public override void DisableChunkObject()
  {
    base.DisableChunkObject();
  }

  public override void Destruct()
  {
    base.Destruct();

    DisableChunkObject();

    RemoveFromPool();
    RemoveFromChunk();

    SpawnExplosionParticles();
    SpawnDebisParticles();

    damageFlash.ResetFlash();
    timerFlash.ResetFlash(); 

    SoundFXManager.instance.PlaySoundFXClip(explosionSoundClip, transform, 
      pitch: new(1, 1.2f)
    );
  }
  #endregion

  public void ResetAttack()
  {
    attackCountDownTimer = 0f;
    hasAttacked = false;
  }

  public void Beep()
  {
    if (beepSoundSource.enabled)
      beepSoundSource.Play();
  }

  public override void DisableSound()
  {
    base.DisableSound();
   
    if (chunkObjectActive)
      beepSoundSource.enabled = false;
  }

  public override void EnableSound()
  {
    base.EnableSound();
    beepSoundSource.enabled = true;
  }

  public void Attack(GameObject target)
  {
    direction = (target.transform.position - transform.position).normalized; 
    transform.position = (Vector2)transform.position + speed * Time.deltaTime * direction;

    AttackCountDownUpdate();
  }

  private void UpdateDifficulty()
  {
    SeekerDifficulty difficulty = gameManager.GetSeekerDifficulty();
    
    speed = difficulty.speed;
  }

  private void UpdateDespawnTimer()
  {
    if (chunkObjectActive) return;

    despawnTimer += Time.deltaTime;
    if (despawnTimer > despawnTimeAfterDisabled)
    {
      RemoveFromPool();
    }
  }

  // If entity move to different CACHED chunk, update its chunk and itself
  private void UpdateChunkPosition()
  {
    if (player == null || hasAttacked || !chunkObjectActive) return;

    int2 relativeIndices = TerrainView.Instance.GetPositionChunkIndices(transform.position);
    int2 indices = TerrainView.Instance.GetActualPositionChunkIndices(relativeIndices);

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

  private void SpawnElectricSparkParticles()
  {
    electricSparkParticlesInstance = Instantiate(electricSparkParticles, transform.position, Quaternion.identity);
  }

  private void SpawnExplosionParticles()
  {
    explosionParticlesInstance = Instantiate(explosionParticles, transform.position, Quaternion.identity);
  }

  private void SpawnDebisParticles()
  {
    debrisParticlesInstance = Instantiate(debrisParticles, transform.position, Quaternion.identity);
  }

  private void SpawnSmokeTrailingParticles()
  {
    smokeTrailingParticlesInstance = Instantiate(smokeTrailingParticles, transform.position, Quaternion.identity);
    smokeTrailingParticlesInstance.transform.SetParent(gameObject.transform);

    if (smokeTrailingParticlesInstance.TryGetComponent(out ParticleAddedScript particleAddedScript))
    {
      float angle = Vector2.SignedAngle(smokeTrailingParticlesInstance.transform.right, Vector2.up);
  
      particleAddedScript.noRotation = true;
      particleAddedScript.defaultRotation = Quaternion.Euler(new Vector3(0, 0, angle));
    }
  }

  private void SelfDeactivate()
  {
    DisableChunkObject();

    healthComponent.SetHealth(0);
    spriteRenderer.color = Color.gray;
    detectionOutline.gameObject.SetActive(false);

    SpawnSmokeTrailingParticles();
    SpawnElectricSparkParticles();
    RagdollSimulate();

    SoundFXManager.instance.PlaySoundFXClip(shortCircuitSoundClip, transform, 
      pitch: new(1, 1.2f)
    );
  }

  private void Hit(GameObject damageSource)
  {
    if (!gameObject.activeSelf) return;
    damageFlash.CallDamageFlash();
  }

  private void AttackCountDownUpdate()
  {
    if (hasAttacked) return;

    attackCountDownTimer += Time.deltaTime;
    if (attackCountDownTimer > attackCountDown)
    {
      // Remove from chunk so when chunk is deloaded, obj is not destroyed
      RemoveFromChunk();

      hasAttacked = true;
      timerFlash.StopTimerFlash();

      seekerElectricWave.ActivateAttack(onAttackEnd: SelfDeactivate);

      SoundFXManager.instance.PlaySoundFXClip(attackSoundClip, transform,
        volume: 0.4f,
        pitch: new(1, 1.2f)
      );
    }
  }

  private void RagdollSimulate()
  {
    rb.bodyType = RigidbodyType2D.Dynamic;
    rb.AddForce(new Vector2(0, UnityEngine.Random.Range(100, 200)));
    rb.AddTorque((UnityEngine.Random.Range(-1, 2) > 0 ? 1 : -1) * UnityEngine.Random.Range(100f, 200f));
  }
}
