using UnityEngine;

public class PenguinWanderState : State
{
  private Penguin penguin;
  private PenguinPlatform? platform;
  private float maxWanderTime;
  private float edgeThreshold = 1f;
  private float wanderTime = 0f;
  private float speed = 0f;
  private Vector2 direction = Vector2.right;
  private Transform transform;
  private float minEdge;
  private float maxEdge;
  private Animator animator;

  private Vector3 scaleRight = new Vector3(1, 1, 1);
  private Vector3 scaleLeft = new Vector3(-1, 1, 1);

  public PenguinWanderState(Penguin penguin)
  {
    this.penguin = penguin;

    animator = penguin.animator;
    speed = penguin.speed;
    transform = penguin.transform;
  }

  public override void OnEnter()
  {
    if (!penguin.gameObject.activeSelf) return;

    penguin.PlayWalkSound();

    maxWanderTime = Random.Range(penguin.wanderTime.x, penguin.wanderTime.y);
    animator.Play(Penguin.PenguinMoveHash);
    platform = penguin.penguinPlatform;
    int directionInt = Random.Range(0, 2);

    if (directionInt > 0)
    {
      direction = Vector2.right;
      penguin.transform.localScale = scaleRight;
    }
    else
    {
      direction = Vector2.left;
      penguin.transform.localScale = scaleLeft;
    }
    
    if (platform != null)
    {
      maxEdge = platform.Value.max.x - edgeThreshold;
      minEdge = platform.Value.min.x + edgeThreshold;
    }

    wanderTime = 0f;
  }

  public override void OnExist()
  {
    if (!penguin.gameObject.activeSelf) return;

    penguin.StopWalkSound();
  }

  public override void OnFixedUpdate()
  {
    base.OnFixedUpdate();
    UpdateWanderTimer(); 
    UpdateMovement();
  }

  private void UpdateMovement()
  {
    if (transform.position.x < minEdge)
    {
      direction = Vector2.right;
      penguin.transform.localScale = scaleRight;
    }
    if (transform.position.x > maxEdge)
    {
      direction = Vector2.left;      
      penguin.transform.localScale = scaleLeft;
    }

    transform.position = (Vector2)transform.position + speed * Time.deltaTime * direction;
  }

  private void UpdateWanderTimer()
  {
    wanderTime += Time.deltaTime;

    if (wanderTime > maxWanderTime)
    {
      wanderTime = 0f;
      stateContext.TransitionTo(penguin.idleState);
    }
  }
}
