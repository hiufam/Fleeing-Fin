using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

[Serializable]
public struct PlayerSaveData
{
  public double height;
  public int coins;
}

[RequireComponent(typeof(Rigidbody2D))]

public class Player : MonoBehaviour, IObserver, ISaveable<PlayerSaveData>
{
  [Header("Stats")]
  public double heightRecord;
  public int balance;
  public SkillsSet skillsSet;

  [Header("Attributes")]
  [SerializeField] private float damageFreezeTime = 0.2f;
  public float damageInvulnerabilityTime = 2f;
  public Vector2 originPosition;
  public Vector2 shotgunOriginPosition;
  public float speed = 1;

  [Header("Particles")]
  [SerializeField] private ParticleSystem electricSparkParticles;


  [Header("SFX")]
  [SerializeField] private AudioSource CoinPickupSoundSource;
  [SerializeField] private AudioSource ItemPickupSoundSource;
  [SerializeField] private AudioClip CoinPickupSoundClip;
  [SerializeField] private AudioClip shockSoundClip;

  [Header("Items")]
  public ShieldBubble shieldBubble;
  public Shockwave shockwave;
  public Shotgun shotgun;
  public Weapon altWeapon;

  [Header("Misc")]
  public FakeShadow fakeShadow;
  public CustomCamera customCamera;
  public Transform itemMount;
  public Transform arm;
  public Scroller backgroundImage;
  public GameObject homeWall;
  public GameObject touchCanvas;
  public InputActionAsset inputActions;


  [Header("Death")]
  public GameObject ragdoll;

  // State Machine
  public StateContext stateContext;
  public PlayerMoveState moveState;
  public PlayerShockedState shockedState;

  [Header("Shock State")]
  public Sprite shockedSprite;

  [Header("Move State")]
  public Sprite moveSprite;

  private bool gameStart = false;
  private bool gameEnded = false;
  private bool gamePaused = false;
  private bool wasWindowUnfocused = false;
  private float movementX;
  private float movementY;
  private float bgDrag = 0.01f;
  private float damageInvulnerabilityTimer = 0f;
  private int coinSoundLoopMax = 5;
  private int coinSoundCount = 0;
  private Rigidbody2D rb;
  private Collider2D cl;
  private SpriteRenderer sprite;
  private Vector2 lookVector = Vector2.right;
  private Vector2 mobileLookVector = Vector2.down; // Make so look for movement take priority
  private PlayerInput playerInput;
  private HealthComponent healthComponent;
  private ShieldComponent shieldComponent;
  private DamageFlash damageFlash;
  private SpriteRenderer spriteRenderer;
  private ParticleSystem electricSparkParticlesInstance;
  private PlayerTouchMovement playerTouchMovement;
  private bool isMobile = false;

  private InputAction attackAction;
  private InputAction touchAction;
  private InputAction tabAction;
  private InputAction pauseAction;

  private Vector2 attackAmt;
  private Vector2 touchInputValue;

  private GameManager gameManager;

  static private Player[] players = new Player[1];
  static public Player[] GetPlayers()
  {
    return players;
  }

  void Awake()
  {
    gameManager = GameManager.Instance;

    // Componentss
    playerInput = GetComponent<PlayerInput>();
    rb = GetComponent<Rigidbody2D>();
    cl = GetComponent<Collider2D>();
    spriteRenderer = GetComponent<SpriteRenderer>();
    sprite = GetComponent<SpriteRenderer>();

    healthComponent = GetComponent<HealthComponent>();
    shieldComponent = GetComponent<ShieldComponent>();
    damageFlash = GetComponent<DamageFlash>();
    skillsSet = GetComponent<SkillsSet>();
    playerTouchMovement = GetComponent<PlayerTouchMovement>();

    players[0] = this;

    isMobile = true;
    // if (Application.isMobilePlatform)
    // {
    //   isMobile = true;
    // }
    // else
    // {
    //   isMobile = false;
    // }

    attackAction = InputSystem.actions.FindAction("Attack");
    touchAction = InputSystem.actions.FindAction("Touch");
    tabAction = InputSystem.actions.FindAction("Tab");
    pauseAction = InputSystem.actions.FindAction("Pause");
  }

  void Start()
  {
    // Input
    EnablePlayerInput();

    // Init 
    // gameManager = GameManager.Instance;
    gameManager.Attach(this);
    gameManager.HealthObserver((int)healthComponent.maxHealth);
    gameManager.ShieldObserver((int)shieldComponent.shield);

    customCamera.StartFollow(gameObject);

    // Initialize states
    // NOTE: Should I add invulnerable state ?
    moveState = new PlayerMoveState(this);
    shockedState = new PlayerShockedState(this);
    stateContext = new StateContext(moveState);

    healthComponent.OnHealthLose = TakeDamage;
    healthComponent.OnNoHealth = EndGame;
    healthComponent.OnHealthChange = (source, finalValue) => HealthCheck((int)finalValue);

    shieldComponent.OnShieldLose = OnHitShield;
    shieldComponent.OnShieldChange = (source, finalValue) => ShieldCheck((int)finalValue);
  }

  void Update()
  {
    UpdateArmRotation();
    UpdateDamageInvulnerabilityTimer();

    Vector2 touchPos = touchAction.ReadValue<Vector2>();
    touchInputValue = touchPos;

    // Cursor.visible = UI.IsPointerOverUIElement(touchInputValue);


    if (tabAction.WasPerformedThisFrame())
      OnTab();

    if (attackAction.WasPressedThisFrame())
      OnAttack();

    if (pauseAction.WasPerformedThisFrame())
      OnPause();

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
    inputActions.FindActionMap("Player").Enable();
    // playerInput.actions.Disable();
    // playerInput.actions.FindActionMap("Player").Enable();
  }

  public void DisablePlayerInput()
  {
    inputActions.FindActionMap("Player").Disable();
    // playerInput.actions.FindActionMap("Player").Disable();
  }

  public void TempReset()
  {
    shockwave.CallShockWave();

    // reset input
    EnablePlayerInput();
    
    // reset skills
    skillsSet.EnableAll();

    // reset weapon
    EquipWeapon(shotgun);
    shotgun.SetEquiped();
    shotgun.gameObject.SetActive(true);
    if (shotgun.TryGetComponent(out Rigidbody2D shotgunRB))
    {
      shotgunRB.simulated = false;
      shotgunRB.bodyType = RigidbodyType2D.Static;
    }

    // reset sprite
    spriteRenderer.sortingLayerName = "Foreground";
    spriteRenderer.sortingOrder = 0;
    spriteRenderer.color = Color.white;

    // reset rb
    rb.bodyType = RigidbodyType2D.Dynamic;
    rb.simulated = true;
    rb.AddForce(Vector2.up * 1000f);

    // reset cl
    cl.enabled = true;
    
    // reset shadow
    fakeShadow.gameObject.SetActive(true);

    // reset ragdoll
    ragdoll.SetActive(false);
    ragdoll.transform.parent = transform;
    ragdoll.transform.localPosition = Vector2.zero;

    // reset camera
    customCamera.StartFollow(gameObject);

    // reset health
    EnterInvulnerable();
    healthComponent.ResetHealth();
  }

  public void Reset()
  {
    TerrainView.Instance.homeWall.SetActive(true);

    // reset input
    EnablePlayerInput();

    // reset skills
    skillsSet.EnableAll();

    // reset position
    transform.position = originPosition;

    // reset weapon
    shotgun.transform.position = shotgunOriginPosition;
    shotgun.transform.rotation = Quaternion.identity;
    shotgun.gameObject.SetActive(true);
    shotgun.SetDefault();
    if (shotgun.TryGetComponent(out Rigidbody2D shotgunRB))
    {
      shotgunRB.simulated = false;
      shotgunRB.bodyType = RigidbodyType2D.Static;
    }

    // reset sprite
    spriteRenderer.sortingLayerName = "Foreground";
    spriteRenderer.sortingOrder = 0;
    spriteRenderer.color = Color.white;

    // reset rb
    rb.bodyType = RigidbodyType2D.Dynamic;
    rb.simulated = false;

    // reset cl
    cl.enabled = true;
    
    // reset shadow
    fakeShadow.gameObject.SetActive(true);

    // reset ragdoll
    ragdoll.SetActive(false);
    ragdoll.transform.parent = transform;
    ragdoll.transform.localPosition = Vector2.zero;

    // reset camera
    customCamera.StartFollow(gameObject);

    // reset health
    healthComponent.ResetHealth();
  }

  public void PlayPickupCoinSound()
  {
    float pitch = 1f + coinSoundCount / (float)coinSoundLoopMax * 0.5f;
    
    CoinPickupSoundSource.pitch = pitch;    
    CoinPickupSoundSource.Play();

    coinSoundCount = (coinSoundCount + 1) % coinSoundLoopMax;
  }

  public void PlayPickupItemSound()
  {
    ItemPickupSoundSource.Play();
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
    if (gameManager.gameStart)
      gameManager.PauseGame();
  }

  // private void OnTouch(InputValue inputValue)
  // {
  //   touchInputValue = inputValue.Get<Vector2>();
  // }

  public void OnTab()
  {
    StartGameTouch(touchInputValue);
    
    if (ControlsManager.Instance.controlType == ControlsManager.ControlType.Touch)
    {
      AttackTouch(touchInputValue);
    }
  }

  public void OnAttack()
  {
    AttackTouch(touchInputValue);
  }

  private void StartGameTouch(Vector2 value)
  {
    if (gameStart || gameEnded) return;
    if (UI.IsPointerOverUIElement(value)) return;

    if (wasWindowUnfocused)
    {
      wasWindowUnfocused = false;
      return;
    }

    StartGame();
    return;
  }

  private void AttackTouch(Vector2 value)
  {
    if (gameEnded || !gameStart || UI.IsPointerOverUIElement(value)) return;

    if (shotgun == null) return;
    shotgun.UseMain(lookVector, gameObject, () =>
    {
      Vector2 forceVector = -1 * shotgun.knockbackForce * lookVector;
      rb.AddForce(forceVector);
    }, dealDamage: gameManager.dealDamageWithShotgun);
  }

  private void HealthCheck(int value)
  {
    gameManager.HealthObserver(value);
  }

  private void ShieldCheck(int value)
  {
    gameManager.ShieldObserver(value);

    if (value > 0) shieldBubble.Enable();
    else shieldBubble.Disable();
  }

  private void StartGame()
  {
    gameManager.StartGame();
    shockwave.CallShockWave();

    spriteRenderer.sortingLayerName = "Player";
    spriteRenderer.sortingOrder = 1;

    shotgun.SetEquiped();

    EquipWeapon(shotgun);
    EquipWeapon(altWeapon);
  }

  private void EndGame()
  {
    EnableWeaponRagdoll();
    EnablePlayerRagdoll();
    
    Disable();
    DisablePlayerInput();

    skillsSet.DisableAll();

    customCamera.StopFollow();

    altWeapon.Remove();
  }

  private void EnableWeaponRagdoll()
  {
    if (shotgun != null)
    {
      // shotgun.transform.parent = null;
      // shotgun.transform.position = transform.position;

      float forceValue = 500f;
      float torqueValue = 500f;

      if (shotgun.TryGetComponent(out Rigidbody2D shotgunRB))
      {
        shotgunRB.simulated = true;

        shotgunRB.bodyType = RigidbodyType2D.Dynamic;
        shotgunRB.gravityScale = 1.5f;
        shotgunRB.linearDamping = 0.1f;
        shotgunRB.angularDamping = 0f;
        shotgunRB.mass = 1f;

        shotgunRB.linearVelocity = rb.linearVelocity;
        shotgunRB.angularVelocity = rb.angularVelocity;

        shotgunRB.AddForce(forceValue * Vector2.up);
        shotgunRB.AddTorque(torqueValue); 
      }

      StartCoroutine(DisableDespawnTimer(shotgun.gameObject));
    }
    
  }

  private void EnablePlayerRagdoll()
  {
    if (ragdoll != null)
    {
      float forceValue = 1000f;
      float torqueValue = 500f;

      ragdoll.SetActive(true);
      ragdoll.transform.parent = null;
      ragdoll.transform.rotation = transform.rotation;

      if (ragdoll.TryGetComponent(out Rigidbody2D ragdollRB))
      {
        ragdollRB.gravityScale = 1.5f;
        ragdollRB.linearDamping = 0.1f;
        ragdollRB.angularDamping = 0f;
        ragdollRB.mass = 1f;

        ragdollRB.linearVelocity = rb.linearVelocity;
        ragdollRB.angularVelocity = rb.angularVelocity;

        ragdollRB.AddForce(forceValue * Vector2.up);
        ragdollRB.AddTorque(torqueValue); 
      }

      StartCoroutine(DisableDespawnTimer(ragdoll));
    }
  }

  private void Disable()
  {
    spriteRenderer.color = new Color(0, 0, 0, 0);
    cl.enabled = false;
    fakeShadow.gameObject.SetActive(false);
    rb.bodyType = RigidbodyType2D.Static;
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

    if (isMobile)
    {
      UpdateMobileLookVector();
    }
    else 
    {
      UpdateDesktopLookVector();
    }

    arm.transform.right = lookVector;
    shotgun.spriteRenderer.flipY = lookVector.x < 0;
  }

  private void UpdateMobileLookVector()
  {
    switch (ControlsManager.Instance.controlType)
    {
      case ControlsManager.ControlType.MovementPad:
        if (playerTouchMovement.isMove)
        {
          lookVector = playerTouchMovement.movementAmount.normalized;
        }
        break;

      case ControlsManager.ControlType.Touch:
        Vector2 pos = Camera.main.ScreenToWorldPoint(touchInputValue);
        lookVector = (pos - (Vector2)transform.position).normalized;
        break;
    }
  }

  private void UpdateDesktopLookVector()
  {
    if (Mouse.current != null)
    {
      Vector2 pos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
      lookVector = (pos - (Vector2)transform.position).normalized;
    }
  }

  private IEnumerator DisableDespawnTimer(GameObject go, float aliveTime = 12f)
  {
    float elapsedTime = 0f;

    while (elapsedTime < aliveTime)
    {
      if (healthComponent.health > 0) yield break;

      elapsedTime += Time.deltaTime;
      yield return null;
    }

    go.SetActive(false);
  }

  // Source: https://discussions.unity.com/t/how-to-freeze-and-unfreeze-my-game/311091
  private IEnumerator FreezeTime(Action onUnfreeze)
  {
    Time.timeScale = 0f;
    yield return new WaitForSecondsRealtime(damageFreezeTime);

    if (gamePaused) yield return new WaitForSeconds(damageFreezeTime);

    Time.timeScale = 1f;

    onUnfreeze();
  }

  private void OnHitShield(GameObject playerShieldDamageSource)
  {
    shieldBubble.SpawnBrokenShieldParticles();
    EnterInvulnerable();
  }

  private void TakeDamage(GameObject playerHealthDamageSource)
  {
    if (!playerHealthDamageSource) return;

    if (playerHealthDamageSource.TryGetComponent(out ChunkObject chunkObject))
    {
      if (chunkObject.Type == ObjectType.Spike ||
          chunkObject.Type == ObjectType.Sweeper ||
          chunkObject.Type == ObjectType.Seeker
        )
      {
        stateContext.TransitionTo(shockedState);
        
        SpawnElectricSparkParticles();

        SoundFXManager.instance.PlaySoundFXClip(shockSoundClip, transform, 1f);
      }
    }

    if (playerHealthDamageSource.TryGetComponent(out Shredder shredder))
    {
      stateContext.TransitionTo(shockedState);

      SpawnElectricSparkParticles();

      SoundFXManager.instance.PlaySoundFXClip(shockSoundClip, transform, 1f);
    }

    StartCoroutine(FreezeTime(onUnfreeze: () =>
    {
      stateContext.TransitionTo(moveState);
      EnterInvulnerable();
    }));
  }

  private void SpawnElectricSparkParticles()
  {
    electricSparkParticlesInstance = Instantiate(electricSparkParticles, transform.position, Quaternion.identity);
  }

  private void EnterInvulnerable()
  {
    healthComponent.isInvulnerable = true;
    // Since damage flash for 0.25 second and 2 second of invulnerability
    damageFlash.CallDamageFlash(isLoop: true, loopCount: (int)(damageInvulnerabilityTime / 0.25));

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
    gameEnded = gameManager.gameEnded;
    gamePaused = gameManager.gamePaused;

    if (isMobile && ControlsManager.Instance.controlType == ControlsManager.ControlType.MovementPad)
    {
      touchCanvas.SetActive(!gamePaused && gameStart && !gameEnded);
      
      if (touchCanvas && !playerTouchMovement.enabled)
        playerTouchMovement.enabled = true;
      if (!touchCanvas && playerTouchMovement.enabled)
        playerTouchMovement.enabled = false;
    }
  }

  // Source: https://www.youtube.com/watch?v=1mf730eb5Wo
  #region Load and Save
  public void Save(ref PlayerSaveData data)
  {
    data.height = Math.Max(gameManager.HeightRecord, gameManager.GetHeightCount());
    data.coins = gameManager.Balance + gameManager.GetCoinCount();
  }

  public void Load(PlayerSaveData data)
  {
    gameManager.HeightRecord = data.height;
    gameManager.Balance = data.coins;

    balance = gameManager.Balance;
    heightRecord = gameManager.HeightRecord;
  }
  #endregion
}
