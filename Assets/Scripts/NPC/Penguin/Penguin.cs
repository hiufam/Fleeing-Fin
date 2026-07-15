using Unity.Mathematics;
using UnityEngine;

public struct PenguinPlatform
{
  public Vector2 min;
  public Vector2 max;
  public Vector2 center;
}

public class Penguin : NPC
{
  public float speed = 2f;

  [Header("State Machine")]
  public float2 idleTime = new float2(1, 2);
  public float2 wanderTime = new float2(2, 3);

  [Header("Object")]
  public SpriteRenderer spriteRenderer;
  public Animator animator;

  public StateContext stateContext;
  public PenguinIdleState idleState;
  public PenguinWanderState wanderState;

  public PenguinPlatform penguinPlatform;
  private Collider2D penguinPlatformCollider;
  private Rigidbody2D rb;

  void Awake()
  {
    // Components
    rb = GetComponent<Rigidbody2D>();

    // Initialize states
    idleState = new PenguinIdleState(this);
    wanderState = new PenguinWanderState(this);
    stateContext = new StateContext();
  }

  void FixedUpdate()
  {
    stateContext.FixedUpdateState();
  }

  void OnCollisionEnter2D(Collision2D collision)
  {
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

      stateContext.TransitionTo(idleState);
    } 
  }
}