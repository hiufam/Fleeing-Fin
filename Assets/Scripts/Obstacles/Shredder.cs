using System;
using Unity.Mathematics;
using UnityEngine;

public enum DestinationCheck
{
  Vertical,
  Horizontal,
}

public class Shredder : MonoBehaviour
{
  [Header("Attributes")]
  public float speed = 1f;
  public float damage = 1f;
  public float speedModifier = 50f;
  public DestinationCheck destinationCheck = DestinationCheck.Vertical;

  [Header("Chunk Removal")]
  public bool removeChunks = true;
  public int deleteThreshold = 3;

  [Header("Misc")]
  public bool autoMove = true;
  public bool playerXSticky = true;
  public bool playerYSticky = true;
  public int2 chunkIndex;
  public Player player;
  public AnimationCurve animationCurve;
  public Vector2 direction = Vector2.up; // WARNING: Remember to normalize

  private TerrainView terrainView;
  private int2? previousChunkIndex;
  private float distanceTotal;
  private float currentSpeed = 0f;
  private bool destinationReached = false;
  private Vector2? destination = null;
  private Vector2 origin;
  private Transform playerTransform;
  private Action onReachDestination;


  void Start()
  {
    terrainView = TerrainView.Instance;
    playerTransform = player.transform;
  }

  // Update is called once per frame
  void Update()
  {
    Vector2 pos = transform.position;
    chunkIndex = terrainView.GetPositionChunkIndices(pos);
    
    UpdateChunkRemoval();

    previousChunkIndex = chunkIndex;
  }

  void FixedUpdate()
  {
    if (destination != null)
    {
      if (destinationReached) return;

      Move(origin, direction);

      if (destinationCheck == DestinationCheck.Vertical && Mathf.Abs(transform.localPosition.y - destination.Value.y) < 1)
      {
        onReachDestination?.Invoke();
        destinationReached = true;
        RemoveDestination();
      }

      if (destinationCheck == DestinationCheck.Horizontal && Mathf.Abs(transform.localPosition.x - destination.Value.x) < 1)
      {
        onReachDestination?.Invoke();
        destinationReached = true;
        RemoveDestination();
      }

      return;
    }

    UpdateMovement();
  }

  void OnCollisionEnter2D(Collision2D collision)
  {
    GameObject gameObject = collision.gameObject;
    Hit(gameObject);
  }

  void OnCollisionStay2D(Collision2D collision)
  {
    GameObject gameObject = collision.gameObject;
    Hit(gameObject);
  }

  public void SetDestination(Vector2 des, Action onReachDestination = null)
  {
    this.onReachDestination = onReachDestination;

    destinationReached = false;
    destination = des;
    distanceTotal = Vector2.Distance(transform.localPosition, des);
    origin = new Vector2(transform.localPosition.x, transform.localPosition.y);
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

  private void UpdateChunkRemoval()
  {
    if (!removeChunks) return;
    if (previousChunkIndex == null || 
        chunkIndex.y != previousChunkIndex.Value.y)
    {
      terrainView.chunksBuffer.RemoveAll((data) => chunkIndex.y - data.y > deleteThreshold);
    }
  }

  private void UpdateMovement()
  {
    if (!autoMove) return;

    transform.position = speed * Time.deltaTime * direction + (Vector2)transform.position;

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
}
