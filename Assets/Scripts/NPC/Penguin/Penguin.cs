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
  public float speed = 2f;
  public Sprite[] skins;

  [Header("State Machine")]
  public float2 idleTime = new float2(1, 2);
  public float2 wanderTime = new float2(2, 3);

  [Header("Object")]
  public SpriteRenderer spriteRenderer;
  public Animator animator;

  public StateContext stateContext;
  public PenguinIdleState idleState;
  public PenguinWanderState wanderState;
  public static readonly int PenguinIdleHash = Animator.StringToHash("Penguin_Idle");
  public static readonly int PenguinMoveHash = Animator.StringToHash("Penguin_Move");


  private int skinIndex = 0;
  public PenguinPlatform penguinPlatform;
  private Collider2D penguinPlatformCollider;
  private Rigidbody2D rb;
  private Transform spriteTransform;

  void Awake()
  {
    // Components
    rb = GetComponent<Rigidbody2D>();

    // Initialize states
    idleState = new PenguinIdleState(this);
    wanderState = new PenguinWanderState(this);
    stateContext = new StateContext();

    spriteTransform = spriteRenderer.transform;

    PickSkin();
  }


  void FixedUpdate()
  {
    if (!active) return;
    stateContext.FixedUpdateState();
  }

  void OnEnable()
  {
    Enable();
  }

  void OnDisable()
  {
    Disable();
  }

  void OnCollisionEnter2D(Collision2D collision)
  {
    if (!active) return;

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

  public override void Disable()
  {
    base.Disable();
    stateContext.TransitionTo(idleState);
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

}