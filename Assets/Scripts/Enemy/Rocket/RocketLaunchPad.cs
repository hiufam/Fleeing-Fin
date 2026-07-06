using UnityEngine;

public class RocketLaunchPad : MonoBehaviour
{
  [SerializeField] private Rocket rocket;
  [SerializeField] private Transform holder;

  public Vector2 destination;
  public AnimationCurve animationCurve;

  public float speed = 10f;
  public float speedModifier = 50f;
  public float attackTime = 1f;
  public float despawnTime = 4f;

  private Vector2 direction;
  private Vector2 lookDirection;
  private Vector2 origin;
  private Transform playerTransform;
  private Player player;
  private bool destinationReached = false;
  private bool attacked = false;
  private float distanceTotal;
  private float currentSpeed = 0f;
  private float attackTimer = 0f;
  private float despawnTimer = 0f;

  void Start()
  {
    player =  Player.GetPlayers()[0];
    playerTransform = player.transform;

    currentSpeed = speed;

    origin = new Vector2(transform.localPosition.x, transform.localPosition.y);
    distanceTotal = Vector2.Distance(transform.localPosition, destination);
    direction = (destination- (Vector2)transform.localPosition).normalized;

    InitHolderRotation();
  }

  void FixedUpdate()
  {
    if (attacked)
    {
      Move(destination, direction);
    }

    if (destinationReached)
    {
      UpdateHolderRotation();
      UpdateAttackTimer();
      UpdateDespawnTimer();
    }

    if (direction == null || destinationReached) return;

    Move(origin, direction);

    if (Vector2.Distance(transform.localPosition, destination) < 0.1)
    {
      destinationReached = true;
    }
  }

  private void InitHolderRotation()
  {
    lookDirection = ((Vector2)playerTransform.position - (Vector2)transform.position).normalized;
    var weaponAngle = Mathf.Atan2(lookDirection.y, lookDirection.x) * Mathf.Rad2Deg;
    holder.rotation = Quaternion.Euler(new Vector3(0, 0, weaponAngle));
  }

  private void UpdateHolderRotation()
  {
    lookDirection = (player.GetFuturePosition() - (Vector2)transform.position).normalized;

    if (rocket != null)
    {
      var weaponAngle = Mathf.Atan2(lookDirection.y, lookDirection.x) * Mathf.Rad2Deg;
      holder.rotation = Quaternion.Euler(new Vector3(0, 0, weaponAngle));
    }
  }

  private void UpdateAttackTimer()
  {
    if (attacked) return;
    attackTimer += Time.deltaTime;

    if (attackTimer > attackTime)
    {
      attacked = true;

      rocket.direction = lookDirection;
      rocket.transform.SetParent(null);
      rocket.Activate();

      // Set variables values for returning
      direction = (origin - (Vector2)transform.localPosition).normalized;
    }
  }

  private void Move(Vector2 origin, Vector2 dir)
  {
    float distanceTraveled = Vector2.Distance(transform.localPosition, origin);

    currentSpeed = speed + speedModifier * animationCurve.Evaluate(distanceTraveled / distanceTotal);
    transform.localPosition = (Vector2)transform.localPosition + currentSpeed * Time.deltaTime * dir;
  }

  private void UpdateDespawnTimer()
  {
    despawnTimer += Time.deltaTime;
    if (despawnTimer > despawnTime)
    {
      Destroy(gameObject);
    }
  }
}
