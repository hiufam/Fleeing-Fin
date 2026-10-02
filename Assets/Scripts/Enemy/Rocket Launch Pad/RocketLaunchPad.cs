using System;
using TMPro;
using UnityEngine;

public class RocketLaunchPad : Enemy
{
  [Header("Attributes")]
  public bool homing = false;
  [SerializeField] private Transform holder;
  [SerializeField] private Rocket rocketPrefab;

  [Header("SFX")]
  [SerializeField] private AudioClip releaseSoundClip;

  [Header("Sprites")]
  [SerializeField] private Sprite defaultSprite;
  [SerializeField] private Sprite homingSprite;

  [Header("Debug")]
  public Vector2 destination;
  public AnimationCurve animationCurve;

  public bool enableAim = true;
  public bool isActivated = false;
  public float speed = 20f;
  public float destinationTolerance = 0.2f;
  public float speedModifier = 50f;
  public float attackTime = 1f;
  public float despawnTime = 4f;

  [Header("Debugger")]
  public bool enableDebugger = false;
  public TextMeshPro debuggerDisplay;

  public Action onDespawn;

  // private Vector2 rocketInitPosition = new Vector2(-1, -1);
  private bool destinationReached = false;
  private bool attacked = false;
  private float distanceTotal;
  private float currentSpeed = 0f;
  private float attackTimer = 0f;
  private float despawnTimer = 0f;
  private Rocket rocket;
  private Vector2 direction;
  private Vector2 lookDirection;
  private Vector2 origin;
  private SpriteRenderer spriteRenderer;
  private Transform playerTransform;
  private Player player;

  private RocketPool rocketPool;
  private GameManager gameManager;

  public override EnemyType EType => EnemyType.RocketLaunchPad;

  void Awake()
  {
    player =  Player.GetPlayers()[0];
    playerTransform = player.transform;

    gameManager = GameManager.Instance;

    rocketPool = EnemeyObjectPool.Instance.rocketPool;

    spriteRenderer = GetComponent<SpriteRenderer>();

    if (enableDebugger)
    {
      debuggerDisplay.gameObject.SetActive(true);
    }
  }

  // void OnEnable()
  // {
  //   Init(); 
  // }

  void OnDisable()
  {
    Deactivate();
  }

  void FixedUpdate()
  {
    if (enableDebugger)
    {
      debuggerDisplay.text = string.Format(
        "Direction: {0}, {1} \n" +
        "Attack Timer: {2} \n" +
        "Attack: {3}"
      , direction.x, direction.y,
      attackTimer,
      attacked.ToString());
    }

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

    if (distanceTotal == 0 || direction == null || origin == null || destinationReached) return;

    Move(origin, direction);

    if (Vector2.Distance(transform.localPosition, destination) < destinationTolerance)
    {
      destinationReached = true;
    }
  }

  public void SetDestination(Vector2 des, Vector2? defaultLookDirection = null)
  {
    destination = des;

    origin = new Vector2(transform.localPosition.x, transform.localPosition.y);
    distanceTotal = Vector2.Distance(transform.localPosition, des);
    direction = (des - (Vector2)transform.localPosition).normalized;

    if (defaultLookDirection != null)
    {
      lookDirection = defaultLookDirection.Value;
    }
    else
    {
      lookDirection = ((Vector2)playerTransform.position - (Vector2)transform.position).normalized;
    }

    var weaponAngle = Mathf.Atan2(lookDirection.y, lookDirection.x) * Mathf.Rad2Deg;
    holder.rotation = Quaternion.Euler(new Vector3(0, 0, weaponAngle)); 
  }

  public void Init()
  {
    isActivated = true;
    destinationReached = false;
    attacked = false;
    enableAim = true;
    distanceTotal = 0f;
    attackTimer = 0f;
    despawnTimer = 0f;

    currentSpeed = speed;

    spriteRenderer.sprite = homing ? homingSprite : defaultSprite;

    InitRocket();
  }

  private void Deactivate()
  {
    isActivated = false;
    holder.rotation = Quaternion.identity;
  }

  private void InitRocket()
  {
    if (rocket) return;
    Rocket poolRocket = (Rocket)rocketPool.pool.Get();

    rocket = poolRocket;
    rocket.homing = homing;
    rocket.transform.SetParent(holder.transform);
    rocket.transform.localPosition = Vector2.zero; 

    rocket.Setup(this);
    rocket.onDestruct = () => rocketPool.pool.Release(poolRocket);

    UpdateDifficulty();
  }

  private void UpdateDifficulty()
  {
    RocketDifficulty difficulty = gameManager.GetRocketDifficulty();
    
    if (rocket)
    {
      rocket.speed = difficulty.speed;
      rocket.damage = difficulty.damage;
    }

    attackTime = difficulty.attackTime;
  }


  private void UpdateHolderRotation()
  {
    if (!enableAim) return;

    lookDirection = (player.GetFuturePosition() - (Vector2)transform.position).normalized;

    if (rocket != null)
    {
      var weaponAngle = Mathf.Atan2(lookDirection.y, lookDirection.x) * Mathf.Rad2Deg;
      holder.rotation = Quaternion.Euler(new Vector3(0, 0, weaponAngle));
    }
  }

  private void UpdateAttackTimer()
  {
    if (attacked || !rocket) return;
    attackTimer += Time.deltaTime;

    if (attackTimer > attackTime)
    {
      attacked = true;

      // Set variables values for returning
      direction = (origin - (Vector2)transform.localPosition).normalized;

      if (rocket.rocketLaunchPad && rocket.rocketLaunchPad.GetEntityId() == GetEntityId())
        Attack(rocket);

      rocket = null;
    }
  }

  private void Attack(Rocket rocket)
  {
    rocket.Activate(lookDirection, player.gameObject);
    SoundFXManager.instance.PlaySoundFXClip(releaseSoundClip, transform, 
      pitch: new(1, 1.2f)
    );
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
      onDespawn?.Invoke();
    }
  }
}
