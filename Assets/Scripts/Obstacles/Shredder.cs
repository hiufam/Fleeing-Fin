using Unity.Mathematics;
using UnityEngine;

public class Shredder : MonoBehaviour
{
  public Player player;
  public AnimationCurve animationCurve;
  public int2 chunkIndex;
  public float speed = 1f;
  public float damage = 1f;
  public float speedModifier = 50f;
  public int deleteThreshold = 3;
  public bool removeChunks = false;

  private TerrainView terrainView;
  private int2? previousChunkIndex;
  private float distanceTotal;
  private float currentSpeed = 0f;
  private bool destinationReached = false;
  private Vector2? destination = null;
  private Vector2 origin;
  private Transform playerTransform;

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
    transform.position = new Vector2(playerTransform.position.x, transform.position.y);

    if (destination != null)
    {
      if (destinationReached) return;

      Move(origin, Vector2.up);

      if (Mathf.Abs(transform.localPosition.y - destination.Value.y) < 1)
      {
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

  public void SetDestination(Vector2 des)
  {
    destinationReached = false;
    destination = des;
    distanceTotal = Vector2.Distance(transform.localPosition, des);
    origin = new Vector2(transform.localPosition.x, transform.localPosition.y);
  }

  public void RemoveDestination()
  {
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
    if (previousChunkIndex == null || 
        chunkIndex.y != previousChunkIndex.Value.y)
    {
      terrainView.chunksBuffer.RemoveAll((data) => chunkIndex.y - data.y > deleteThreshold);
    }
  }

  private void UpdateMovement()
  {
    Vector3 movement = new Vector3(0, 1);
    transform.position += speed * Time.deltaTime * movement;
  }
  private void Hit(GameObject gameObject)
  {
    if (gameObject.TryGetComponent(out HealthComponent healthComponent))
    {
      healthComponent.AffectHealth(-damage, this.gameObject);
    }
  }
}
