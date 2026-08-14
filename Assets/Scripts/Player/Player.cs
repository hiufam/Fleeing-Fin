using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
[RequireComponent(typeof(Rigidbody2D))]

public class Player : MonoBehaviour, IObserver
{
  [Header("Attributes")]
  [SerializeField] private float damageInvulnerabilityTime = 2f;
  [SerializeField] private float damageFreezeTime = 0.2f;
  public float speed = 1;

  [Header("Items")]
  public ShieldBubble shieldBubble;
  public Shockwave shockwave;
  public Shotgun shotgun;
  public Weapon altWeapon;

  [Header("Misc")]
  [SerializeField] private FakeShadow fakeShadow;
  public Transform itemMount;
  public Transform arm;
  public Aquarium aquarium;
  public Scroller backgroundImage;

  // State Machine
  public StateContext stateContext;
  public PlayerMoveState moveState;
  public PlayerShockedState shockedState;

  [Header("Shock State")]
  public Sprite shockedSprite;

  [Header("Move State")]
  public Sprite moveSprite;


  private int UILayer = 5;

  private bool gameStart = false;
  private bool gamePaused = false;
  private bool wasWindowUnfocused = false;
  private float movementX;
  private float movementY;
  private float bgDrag = 0.01f;
  private float damageInvulnerabilityTimer = 0f;
  private Rigidbody2D rb;
  private Collider2D cl;
  private SpriteRenderer sprite;
  private Vector2 touchPosition;
  private Vector2 lookVector = Vector2.right;
  private Vector2 mobileLookVector = Vector2.down; // Make so look for movement take priority
  private PlayerInput playerInput;
  private HealthComponent healthComponent;
  private ShieldComponent shieldComponent;
  private DamageFlash damageFlash;
  private SpriteRenderer spriteRenderer;
  private GameManager gameManager;

  static private Player[] players = new Player[1];
  static public Player[] GetPlayers()
  {
    return players;
  }

  void Awake()
  {
    players[0] = this;
  }

  void Start()
  {
    // Components
    playerInput = GetComponent<PlayerInput>();
    rb = GetComponent<Rigidbody2D>();
    cl = GetComponent<Collider2D>();
    spriteRenderer = GetComponent<SpriteRenderer>();
    sprite = GetComponent<SpriteRenderer>();
    healthComponent = GetComponent<HealthComponent>();
    shieldComponent = GetComponent<ShieldComponent>();
    damageFlash = GetComponent<DamageFlash>();

    // Input
    EnablePlayerInput();

    // Init 
    gameManager = GameManager.Instance;
    gameManager.Attach(this);
    gameManager.SetHealth((int)healthComponent.maxHealth);

    // Initialize states
    moveState = new PlayerMoveState(this);
    shockedState = new PlayerShockedState(this);
    stateContext = new StateContext(moveState);
    // NOTE: Should I add invulnerable state ?

    healthComponent.OnLoseHealth = (source) => OnHit(source);
    healthComponent.OnAffectHealth = (source, finalValue) =>
    {
      gameManager.SetHealth((int)finalValue);
    };

    shieldComponent.OnLoseShield = (source) => OnHitShield(source);
    shieldComponent.OnAffectShield = (source, finalValue) =>
    {
      if (finalValue > 0) shieldBubble.Enable();
      else shieldBubble.Disable();
    };
  }

  void Update()
  {
    UpdateArmRotation();
    UpdateDamageInvulnerabilityTimer();

    fakeShadow.UpdateShadowLocation(flipX: sprite.flipX);
  }

  void FixedUpdate()
  {
    Vector3 movement = new Vector3(movementX, movementY);
    transform.position += speed * Time.deltaTime * movement;

    if (backgroundImage != null)
    {
      backgroundImage.ScrollImage(rb.linearVelocityX * bgDrag * Time.deltaTime, rb.linearVelocityY * bgDrag * Time.deltaTime);
    }

    UpdateSpriteAndRotation();
  }

  // Prevent from refocusing back to application to immediately start the game
  private void OnApplicationFocus(bool hasFocus)
  {
    if (!hasFocus)
    {
      wasWindowUnfocused = true;
    }
  }

  public Vector2 GetFuturePosition(float futureTime = 0.4f)
  {
    Vector2 pos = futureTime * (rb.linearVelocity + Vector2.down * rb.gravityScale) + (Vector2)transform.position;
    return pos;
  }

  public void EnablePlayerInput()
  {
    if (playerInput)
    {
      playerInput.actions.Disable();
      playerInput.actions.FindActionMap("Player").Enable();

      if (Application.isMobilePlatform)
      {
        playerInput.SwitchCurrentControlScheme("Gamepad", Gamepad.current);
      }
      else
      {
        playerInput.SwitchCurrentControlScheme("Keyboard&Mouse", Mouse.current, Keyboard.current);
      }
    }
  }

  public void DisablePlayerInput()
  {
    if (playerInput)
    {
      playerInput.actions.FindActionMap("Player").Disable();
    }
  }

  private void EquipWeapon(Weapon weapon)
  {
    if (weapon == null) return;

    if (weapon.isSkill)
    {
      weapon.transform.position = transform.position;
    }
    else
    {
      weapon.transform.position = itemMount.position;
    }

    weapon.SetHolder(transform);
    weapon.transform.SetParent(itemMount.transform);
    weapon.transform.localRotation = Quaternion.identity;
  }

  private void OnDrawGizmos()
  {
    if (rb != null)
    {
      // Set the color for the line
      Gizmos.color = Color.red;

      // Draw line from this object's position to the target's position
      Gizmos.DrawLine(transform.position, rb.linearVelocity + (Vector2)transform.position);

    }
  }

  private void OnPause()
  {
    gameManager.PauseGame();
  }

  private void OnMove(InputValue movementValue)
  {
    Vector2 movementVector = movementValue.Get<Vector2>();

    movementX = movementVector.x;
    movementY = movementVector.y;
  }

  private void OnLook(InputValue value)
  {
    if (playerInput.currentControlScheme == "Gamepad")
    {
      Vector2 lookVector = value.Get<Vector2>().normalized;
      if (lookVector != Vector2.zero)
      {
        mobileLookVector = lookVector;
        this.lookVector = mobileLookVector;

        arm.transform.right = lookVector;
      }
    }
  }
  private void OnTouch(InputValue inputValue)
  {
    touchPosition = inputValue.Get<Vector2>();
  }
  private void OnAttack(InputValue inputValue)
  {
    if (!gameStart)
    {
      if (wasWindowUnfocused)
      {
        wasWindowUnfocused = false;
        return;
      }

      if (IsPointerOverUIElement(touchPosition)) return;

      StartGame();
      return;
    }

    if (shotgun == null) return;

    if (playerInput.currentControlScheme == "Gamepad")
    {
      lookVector = mobileLookVector;
    }

    shotgun.UseMain(lookVector, gameObject, () =>
    {
      Vector2 forceVector = -1 * shotgun.knockbackForce * lookVector;
      rb.AddForce(forceVector);
    });
  }

  // Secondary use. Apply no knockback
  private void OnAltAttack(InputValue inputValue)
  {
    if (shotgun == null) return;

    if (playerInput.currentControlScheme == "Gamepad")
    {
      Vector2 lookVector = inputValue.Get<Vector2>().normalized;
      if (lookVector != Vector2.zero)
      {
        this.lookVector = lookVector;
        arm.transform.right = lookVector;
      }
    }

    Action<bool> onUse = (isUsed) =>
    {
      Vector2 forceVector = -1 * lookVector;
      rb.AddForce(forceVector);

      mobileLookVector = lookVector;
    };

    altWeapon.Use(lookVector, onUse: onUse);
  }

  private void StartGame()
  {
    gameManager.StartGame();

    aquarium.Explode(this);
    shockwave.CallShockWave();

    spriteRenderer.sortingLayerName = "Player";
    spriteRenderer.sortingOrder = 1;

    if (shotgun.TryGetComponent(out SpriteRenderer weaponSpriteRenderer))
    {
      weaponSpriteRenderer.sortingLayerName = "Player";
      weaponSpriteRenderer.sortingOrder = 2;
    }

    EquipWeapon(shotgun);
    EquipWeapon(altWeapon);
  }

  private void UpdateDamageInvulnerabilityTimer()
  {
    if (!healthComponent.isInvulnerable) return;

    damageInvulnerabilityTimer += Time.deltaTime;

    if (damageInvulnerabilityTimer > damageInvulnerabilityTime)
    {
      ExitInvulnerable();
      return;
    }
  }

  private void UpdateArmRotation()
  {
    if (!gameStart || gamePaused) return;

    if (playerInput.currentControlScheme == "Gamepad")
    {
      var weaponAngle = Vector2.SignedAngle(Vector2.right, lookVector);
      arm.rotation = Quaternion.Euler(new Vector3(0, 0, weaponAngle));
    }
    else if (Mouse.current != null)
    {
      Vector2 pos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
      lookVector = (pos - (Vector2)transform.position).normalized;

      arm.transform.right = lookVector;
    }

    if (lookVector.x > 0)
    {
      shotgun.spriteRenderer.flipY = false;
    }
    if (lookVector.x < 0)
    {
      shotgun.spriteRenderer.flipY = true;
    }
  }

  // Source: https://discussions.unity.com/t/how-to-freeze-and-unfreeze-my-game/311091
  private IEnumerator FreezeTime(Action onUnfreeze)
  {
    Time.timeScale = 0f;
    yield return new WaitForSecondsRealtime(damageFreezeTime);
    Time.timeScale = 1f;

    onUnfreeze();
  }

  private void OnHitShield(GameObject source)
  {
    shieldBubble.SpawnBrokenShieldParticles();
    EnterInvulnerable();
  }

  private void OnHit(GameObject source)
  {
    if (source.TryGetComponent(out ChunkObject chunkObject))
    {
      if (chunkObject.Type == ObjectType.Spike ||
          chunkObject.Type == ObjectType.Sweeper ||
          chunkObject.Type == ObjectType.Seeker
        )
      {
        stateContext.TransitionTo(shockedState);
      }
    }

    if (source.TryGetComponent(out Shredder shredder))
    {
      stateContext.TransitionTo(shockedState);
    }

    StartCoroutine(FreezeTime(onUnfreeze: () =>
    {
      stateContext.TransitionTo(moveState);
      EnterInvulnerable();
    }));
  }

  private void EnterInvulnerable()
  {
    healthComponent.isInvulnerable = true;
    // Since damage flash for 0.25 second and 2 second of invulnerability
    damageFlash.CallDamageFlash(isLoop: true, loopCount: 8);

    LayerMask mask = LayerMask.GetMask("Enemy");
    cl.excludeLayers = mask;
  }

  private void ExitInvulnerable()
  {
    healthComponent.isInvulnerable = false;
    damageInvulnerabilityTimer = 0f;

    cl.excludeLayers = 0;
  }

  private void UpdateSpriteAndRotation()
  {
    if (rb.linearVelocityX > 0)
    {
      sprite.flipX = false;
    }

    if (rb.linearVelocityX < 0)
    {
      sprite.flipX = true;
    }

    var angle = Vector2.SignedAngle((sprite.flipX ? -1 : 1) * Vector2.right, rb.linearVelocity);
    transform.rotation = Quaternion.Euler(new Vector3(0, 0, angle));
  }

  public void ObserserUpdate(IObserverableSubject subject)
  {
    GameManager gameManager = (GameManager)subject;

    gameStart = gameManager.gameStart;
    gamePaused = gameManager.gamePaused;
  }


  // Source: https://discussions.unity.com/t/how-to-detect-if-mouse-is-over-ui/821330
  //Returns 'true' if we touched or hovering on Unity UI element.
  public bool IsPointerOverUIElement(Vector3 clickPos)
  {
    return IsPointerOverUIElement(GetEventSystemRaycastResults(clickPos));
  }


  //Returns 'true' if we touched or hovering on Unity UI element.
  private bool IsPointerOverUIElement(List<RaycastResult> eventSystemRaysastResults)
  {
    for (int index = 0; index < eventSystemRaysastResults.Count; index++)
    {
      RaycastResult curRaysastResult = eventSystemRaysastResults[index];
      if (curRaysastResult.gameObject.layer == UILayer)
        return true;
    }
    return false;
  }


  //Gets all event system raycast results of current mouse or touch position.
  static List<RaycastResult> GetEventSystemRaycastResults(Vector3 clickPos)
  {
    PointerEventData eventData = new PointerEventData(EventSystem.current);
    eventData.position = clickPos;

    List<RaycastResult> raysastResults = new List<RaycastResult>();
    EventSystem.current.RaycastAll(eventData, raysastResults);
    return raysastResults;
  }
}
