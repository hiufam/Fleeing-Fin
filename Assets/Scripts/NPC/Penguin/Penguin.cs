using System.Collections;
using System.Xml;
using TMPro;
using Unity.Mathematics;
using UnityEngine;

public struct PenguinData
{
  public int skinIndex;
}

public struct PenguinPlatform
{
  public Vector2 min;
  public Vector2 max;
  public Vector2 center;
}

public class Penguin : NPC
{
  [Header("Attributes")]
  public float speed = 2f;
  public float quackInterval = 3f;
  public float quackChance = 0.2f;
  public Sprite[] skins;
  public SpriteRenderer spriteRenderer;
  public Animator animator;

  [Header("SFX")]
  [SerializeField] private AudioClip quackSoundClip;
  [SerializeField] private AudioSource quackSoundSource;
  [SerializeField] private AudioSource walkSoundSource;
  [SerializeField] private AudioClip hurtSoundClip;


  [Header("State Machine")]
  public float2 idleTime = new float2(1, 2);
  public float2 wanderTime = new float2(2, 3);

  [Header("Debugger")]
  public bool isDebugging = false;
  public TextMeshPro activeTextDisplay;
  public TextMeshPro stateTextDisplay;

  public StateContext stateContext;
  public PenguinIdleState idleState;
  public PenguinWanderState wanderState;
  public static readonly int PenguinIdleHash = Animator.StringToHash("Penguin_Idle");
  public static readonly int PenguinMoveHash = Animator.StringToHash("Penguin_Move");

  private int skinIndex = 0;
  private float despawnTime = 10f;
  public PenguinPlatform? penguinPlatform;
  private Collider2D penguinPlatformCollider;
  private Rigidbody2D rb;
  private Collider2D cl;
  private Transform spriteTransform;
  private Coroutine quackCoroutine;
  private LayerMask destructLayer;
  private LayerMask defaultLayers;

  #region Data Fetching
  public override object GetData()
  {
    return new PenguinData()
    {
      skinIndex = skinIndex
    };
  }

  public override void LoadData(object data)
  {
    if (data == null) return;
    PenguinData pData = (PenguinData)data;

    skinIndex = pData.skinIndex;
    spriteRenderer.sprite = skins[skinIndex];
  }
  #endregion

  #region Object Creation
  private void Awake()
  {
    // Components
    rb = GetComponent<Rigidbody2D>();
    cl = GetComponent<BoxCollider2D>();

    // Initialize states
    idleState = new PenguinIdleState(this);
    wanderState = new PenguinWanderState(this);
    stateContext = new StateContext();

    defaultLayers = LayerMask.GetMask("Player Projectile", "Default");
    destructLayer = LayerMask.GetMask("Default");

    spriteTransform = spriteRenderer.transform;

    PickSkin();

    if (isDebugging)
    {
      activeTextDisplay.gameObject.SetActive(true);
      stateTextDisplay.gameObject.SetActive(true);
    }
  }

  private void Start()
  {
    StartChunkObject();

    // playerProjectileLayer = LayerMask.NameToLayer("Player Projectile");    
    // defaultLayer = LayerMask.NameToLayer("Default");
  }

  private void FixedUpdate()
  {
    if (chunkObjectActive)
    {
      stateContext.FixedUpdateState();
    }

    if (isDebugging)
    {
      activeTextDisplay.text = chunkObjectActive.ToString();

      if (stateContext.state != null)
        stateTextDisplay.text = stateContext.state.ToString();
    }
  }

  private void OnEnable()
  {
    EnableChunkObject();
    cl.includeLayers = defaultLayers;
    cl.excludeLayers = ~defaultLayers;
  }

  private void OnDisable()
  {
    DisableChunkObject();
  }

  private void OnCollisionEnter2D(Collision2D collision)
  {
    if (!chunkObjectActive) return;

    GameObject gameObject = collision.gameObject;
    if (gameObject.layer == 0) // Default Layer
    {
      penguinPlatformCollider = gameObject.GetComponent<Collider2D>();
      
      penguinPlatform = new PenguinPlatform()
      {
        center = penguinPlatformCollider.bounds.center,
        min = penguinPlatformCollider.bounds.min,
        max = penguinPlatformCollider.bounds.max,
      };

      int i = UnityEngine.Random.Range(0, 2);
      if (i > 0)
      {
        stateContext.TransitionTo(wanderState);
      }
      else
      {
        stateContext.TransitionTo(idleState);        
      }
    } 
  }
  #endregion

  #region Chunk Object
  public override void EnableChunkObject()
  {
    base.EnableChunkObject();

    Reanimate();

    quackCoroutine = StartCoroutine(Quack());
  }

  public override void DisableChunkObject()
  {
    base.DisableChunkObject();

    animator.speed = 0f;
    penguinPlatform = null;

    if (quackCoroutine != null)
      StopCoroutine(quackCoroutine);

    StopWalkSound();
  }

  public override void Destruct()
  {
    base.Destruct();

    DisableChunkObject();
    StartCoroutine(Despawn());

    if (Chunk != null)
      RemoveFromChunk();
  
    cl.includeLayers = destructLayer;
    cl.excludeLayers = ~destructLayer;
  }
  #endregion

  public void Knockback(Vector2 direction, bool fromBullet = false)
  {
    if (chunkObjectActive)
    {
      rb.AddForce(700f * direction);
      rb.AddTorque(UnityEngine.Random.Range(0, 2) > 0 ? -200 : 200);
      
      if (fromBullet)
      {
        SoundFXManager.instance.PlaySoundFXClip(hurtSoundClip, transform, 
          pitch: new(1.5f, 1.7f),
          volModifer: 0.5f
        );
      }
    }
  }

  public void Reanimate()
  {
    animator.speed = 1f;
    transform.rotation = Quaternion.identity;
    rb.angularVelocity = 0f;
    rb.linearVelocity = Vector2.zero;
  }

  public void PlayWalkSound()
  {
    walkSoundSource.Play();
  }


  public void StopWalkSound()
  {
    walkSoundSource.Stop();
  }

  private void PickSkin()
  {
    if (skins != null)
    {
      int index = UnityEngine.Random.Range(0, skins.Length);
      skinIndex = index;
      Sprite skinSprite = skins[index];

      spriteRenderer.sprite = skinSprite;
    }
  }

  private IEnumerator Despawn()
  {
    float elapsedTime = 0f;

    while(elapsedTime < despawnTime)
    {
      elapsedTime += Time.deltaTime;
      yield return null;
    }

    RemoveFromPool();
  }

  private IEnumerator Quack()
  {
    float elapsedTime = 0f;

    while (elapsedTime < quackInterval)
    {
      elapsedTime += Time.deltaTime;

      if (elapsedTime >= quackInterval)
      {
        float chance = UnityEngine.Random.value;

        if (chance < quackChance)
        {
          float pitch = UnityEngine.Random.Range(0.5f, 1.5f);
          
          quackSoundSource.pitch = pitch;
          quackSoundSource.Play();
        }
          
        elapsedTime = 0f;
      }

      yield return null;
    }
  }
}