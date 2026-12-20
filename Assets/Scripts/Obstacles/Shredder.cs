using System;
using System.Linq.Expressions;
using Unity.Mathematics;
using UnityEngine;

public enum DestinationCheck
{
  Vertical,
  Horizontal,
}

[Serializable]
public struct ShredderDifficulty
{
  public float speed;
} 

public class Shredder : MonoBehaviour, IObserver
{
  [Header("Attributes")]
  public float speed = 5f;
  public float damage = 1f;
  public float speedModifier = 50f;
  public float closingSpeed = 5f; // used for moving to next destination
  public DestinationCheck destinationCheck = DestinationCheck.Vertical;
  public Vector2 originPosition;

  [Header("Misc")]
  public bool autoMove = true;
  public bool playerXSticky = true;
  public bool playerYSticky = true;
  public bool destinationReached = false;
  public Player player;
  public AnimationCurve animationCurve;
  public Vector2 direction = Vector2.up; // WARNING: Remember to normalize
  public Vector2? destination = null;

  [Header("Debug")]
  public bool enableDebug = false;
  public Vector2 destinationPos;

  private bool gameStart = false;
  private float distanceTotal;
  private float currentSpeed = 0f;
  private Vector2 origin;
  private Transform playerTransform;
  private Action onReachDestination;

  private TerrainView terrainView;
  private GameManager gameManager;

  private void Awake()
  {
    terrainView = TerrainView.Instance;
    gameManager = GameManager.Instance;
  }

  private void Start()
  {

    gameManager.Attach(this);
    gameStart = gameManager.gameStart;

    playerTransform = player.transform;
  }

  private void Update()
  {
    if (enableDebug)
    {
      if (destination != null)
        destinationPos = destination.Value;
    }
  }

  void FixedUpdate()
  {
    if (destination != null)
    {
      UpdateMovementDestination();
    }
    else
    {
      UpdateMovement();
    }
  }

  private void UpdateMovementDestination()
  {
    if (destinationReached) return;

    float distanceTravel = 0f;

    if (destinationCheck == DestinationCheck.Vertical)
    {
      distanceTravel = Mathf.Abs(transform.position.y - origin.y);
    }

    if (destinationCheck == DestinationCheck.Horizontal)
    {
      distanceTravel = Mathf.Abs(transform.position.x - origin.x);
    }

    Move2(direction, distanceTravel);

    if (distanceTotal - distanceTravel < 2)
    {
      onReachDestination?.Invoke();
      destinationReached = true;
      RemoveDestination(); 
    }
  }

  void OnCollisionEnter2D(Collision2D collision)
  {
    GameObject gameObject = collision.gameObject;
    if (gameObject.layer == 3 && (terrainView.removalHeightLoopMultiplier >= terrainView.heightLoopMultiplier))
    {
      Hit(gameObject);
    }
  }

  void OnCollisionStay2D(Collision2D collision)
  {
    GameObject gameObject = collision.gameObject;
    if (gameObject.layer == 3 && (terrainView.removalHeightLoopMultiplier >= terrainView.heightLoopMultiplier))
    {
      Hit(gameObject);
    }
  }

  public void Reset()
  {
    transform.position = originPosition;
  }

  public void SetDestination(Vector2 des, Action onReachDestination = null)
  {
    this.onReachDestination = onReachDestination;

    destinationReached = false;
    destination = des;

    if (destinationCheck == DestinationCheck.Vertical)
    {
      distanceTotal = Mathf.Abs(transform.position.y - des.y);
    }
    else
    {
      distanceTotal = Mathf.Abs(transform.position.x - des.x);      
    }

    origin = new Vector2(transform.localPosition.x, transform.localPosition.y);
    closingSpeed = speed;
  }

  public void RemoveDestination()
  {
    onReachDestination = null;
    destination = null;
  }

  private void Move(Vector2 origin, Vector2 dir)
  {
    float distanceTraveled = Vector2.Distance(transform.localPosition, origin);

    currentSpeed = speed + speedModifier * animationCurve.Evaluate(distanceTraveled / distanceTotal);    
    transform.localPosition = (Vector2)transform.localPosition + currentSpeed * Time.deltaTime * dir;
  }

  private void Move2(Vector2 dir, float distanceTravel)
  {
    float eval = Mathf.Max(0, animationCurve.Evaluate(distanceTravel / distanceTotal));
    currentSpeed = closingSpeed + speedModifier * eval;

    transform.localPosition = (Vector2)transform.localPosition + currentSpeed * Time.fixedDeltaTime * dir;

    if (playerXSticky)
    {
      transform.position = new Vector2(playerTransform.position.x, transform.position.y);
    }
  }

  private void UpdateMovement()
  {
    if (!autoMove) return;

    if (destination == null)
    {
      transform.position = speed * Time.deltaTime * direction + (Vector2)transform.position;
    }

    if (playerXSticky)
    {
      transform.position = new Vector2(playerTransform.position.x, transform.position.y);
    }
  }
  private void Hit(GameObject gameObject)
  {
    if (gameObject.TryGetComponent(out HealthComponent healthComponent))
    {
      healthComponent.AffectHealth(-damage, this.gameObject);
    }
  }

  public void ObserserUpdate(IObserverableSubject subject)
  {
    GameManager gameManager = (GameManager)subject;
    gameStart = gameManager.gameStart;
  }
}
