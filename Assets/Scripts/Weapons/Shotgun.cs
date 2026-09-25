using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.Rendering.Universal;

public class Shotgun : Weapon
{
  [Header("Decorators")]
  [SerializeField] private Light2D muzzleFlash;
  [SerializeField] private SpriteRenderer muzzleSpriteRenderer;
  [SerializeField] private GameObject shellPrefab;
  [SerializeField] private Transform casingSpawnPosition;

  [Header("SFX")]
  [SerializeField] private AudioClip shotgunSoundClip; 
  [SerializeField] private AudioClip pumpSoundClip; 
  [SerializeField] private AudioClip altShotSoundClip;

  [Header("Attributes")]
  public float muzzleFlashTime = 0.1f;
  public SpriteRenderer spriteRenderer;
  public Sprite defaultSprite;
  public Sprite equipedSprite;

  [Header("Main Usage Attributes")]
  public float mainNextUseTimeStamp = 0f;
  public float mainCoolDown = 0.5f;
  public float knockbackForce = 200.0f;
  public int bulletsCount = 1;
  public Bullet bulletPrefab;
  public float shotSpread = 0f;

  [Header("Alt Usage Attributes")]
  public Transform projectileSpawnPosition;
  public int secondaryBulletsCount = 1;
  public Projectile secondaryBulletPrefab;
  public float secondaryShotSpread = 0f;
  public float secondaryShotInitSpread = 0f;
  
  private bool secondaryShotInitSpreadUsed = false;
  private bool enableMuzzleFlash = false;
  private float projectilePositionOffset = 0.5f;
  private float muzzleFlashTimer = 0f;
  private Animation anim;
  private ProjectileObjectPool projectileObjectPool;
  private ObjectPool<Projectile> bulletPool;
  private ObjectPool<Projectile> slugPool;

  void Awake()
  {
    spriteRenderer = GetComponent<SpriteRenderer>();
  }

  protected override void OnStart()
  {
    projectileObjectPool = ProjectileObjectPool.Instance;

    bulletPool = projectileObjectPool.bulletPool.pool;
    slugPool = projectileObjectPool.slugPool.pool;

    anim = gameObject.GetComponent<Animation>();
  }
  protected override void OnUpdate()
  {
    UpdateMuzzleFlashTimer();
  }

  protected override void OnRemove()
  {
    Debug.Log("Weapon " + gameObject.name + " removal function doesn't exist");
  }

  public void SetDefault()
  {
    spriteRenderer.sprite = defaultSprite;
    spriteRenderer.sortingLayerName = "Foreground";
    spriteRenderer.sortingOrder = 1;
    spriteRenderer.flipY = false;
  }

  public void SetEquiped()
  {
    spriteRenderer.sprite = equipedSprite;
    spriteRenderer.sortingLayerName = "Player";
    spriteRenderer.sortingOrder = 2;
  }

  public void UseMain(Vector2 direction, GameObject origin, Action onUse, bool dealDamage = false)
  {
    if (mainNextUseTimeStamp > Time.time) return;
    StartMuzzleFlash();
    SpawnShotgunShell();
    
    onUse?.Invoke();
    mainNextUseTimeStamp = Time.time + mainCoolDown;  

    Projectile projectilePrefab = bulletPrefab;
    int projectilesCount = bulletsCount;
    float projectileSpread = shotSpread;

    if (projectileSpawnPosition != null && projectilePrefab != null)
    {
      for (int i = 0; i < projectilesCount; i++)
      {
        float spawnOffset = UnityEngine.Random.Range(-projectilePositionOffset, projectilePositionOffset);
        Vector2 spawnPosition = new Vector2(projectileSpawnPosition.position.x, projectileSpawnPosition.position.y + spawnOffset);

        // Projectile projectile = Instantiate(projectilePrefab, spawnPosition, Quaternion.identity);
        Bullet projectile = (Bullet)bulletPool.Get();
        projectile.pool = bulletPool;
        projectile.transform.position = spawnPosition;
        projectile.ToggleDamageBox(dealDamage);
        
        // Set projectile origin
        projectile.origin = origin;

        float spreadAngle = UnityEngine.Random.Range(-projectileSpread, projectileSpread) * Mathf.Deg2Rad;

        // https://matthew-brett.github.io/teaching/rotation_2d.html
        Vector2 newDirection = new Vector2(
          Mathf.Cos(spreadAngle) * direction.x - Mathf.Sin(spreadAngle) * direction.y,
          Mathf.Sin(spreadAngle) * direction.x + Mathf.Cos(spreadAngle) * direction.y
        );

        projectile.direction = newDirection;

        float angle = Vector2.SignedAngle(Vector2.right, newDirection);
        projectile.transform.rotation = Quaternion.Euler(new Vector3(0, 0, angle));
      }
    }

    SoundFXManager.instance.PlaySoundFXClip(shotgunSoundClip, transform, 
      volume: 1f, 
      pitch: new(1, 1.2f)
    );

    SoundFXManager.instance.PlaySoundFXClip(pumpSoundClip, transform, 
      volume: 0.1f, 
      pitch: new(1, 1.2f)
    );

    anim.Play("Shoot");
  }

  protected override bool OnUse(Vector2 direction, GameObject origin)
  {
    StartMuzzleFlash();
    SpawnShotgunShell();

    Projectile projectilePrefab = secondaryBulletPrefab;
    int projectilesCount = secondaryBulletsCount;
    float projectileSpread = secondaryShotSpread;

    if (projectileSpawnPosition != null && projectilePrefab != null)
    {
      for (int i = 0; i < projectilesCount; i++)
      {

        // Projectile projectile = Instantiate(projectilePrefab, projectileSpawnPosition.position, Quaternion.identity);
        Projectile projectile = slugPool.Get();
        projectile.pool = slugPool;
        projectile.transform.position = projectileSpawnPosition.position;

        // Set projectile origin
        projectile.origin = origin;

        float spreadAngle = UnityEngine.Random.Range(-projectileSpread, projectileSpread) * Mathf.Deg2Rad;
        
        if (secondaryShotInitSpreadUsed == false)
        {
          spreadAngle = 0f;
          secondaryShotInitSpreadUsed = true;
        }

        // https://matthew-brett.github.io/teaching/rotation_2d.html
        Vector2 newDirection = new Vector2(
          Mathf.Cos(spreadAngle) * direction.x - Mathf.Sin(spreadAngle) * direction.y,
          Mathf.Sin(spreadAngle) * direction.x + Mathf.Cos(spreadAngle) * direction.y
        );

        projectile.direction = newDirection;

        float angle = Vector2.SignedAngle(Vector2.right, newDirection);
        projectile.transform.rotation = Quaternion.Euler(new Vector3(0, 0, angle));
      }

      secondaryShotInitSpreadUsed = false;
    }

    anim.Play("Shoot");

    SoundFXManager.instance.PlaySoundFXClip(altShotSoundClip, transform, 
      volume: 0.8f, 
      pitch: new(1, 1.2f)
    );

    return true;
  }

  private void StartMuzzleFlash()
  {
    enableMuzzleFlash = true;
    muzzleFlash.intensity = 5f;
    muzzleSpriteRenderer.enabled = true;
  }

  private void UpdateMuzzleFlashTimer()
  {
    if (enableMuzzleFlash)
    {
      muzzleFlashTimer += Time.deltaTime;
      
      if (muzzleFlashTimer > muzzleFlashTime)
      {
        enableMuzzleFlash = false;
        muzzleSpriteRenderer.enabled = false;

        muzzleFlash.intensity = 0f;
        muzzleFlashTimer = 0f;
      }
    }
  }

  private void SpawnShotgunShell()
  {
    GameObject shell = Instantiate(shellPrefab, casingSpawnPosition.position, Quaternion.identity);
    if (shell.TryGetComponent(out Rigidbody2D shellRB))
    {
      shellRB.AddForceY(500f);
      shellRB.AddForceX(UnityEngine.Random.Range(100f, 200f));
      shellRB.AddTorque(100f);
    }

    StartCoroutine(DespawnShotgunShell(shell));
  }

  private IEnumerator DespawnShotgunShell(GameObject shell, float despawnTime = 2)
  {
    float elapsedTime = 0f;
    
    while (elapsedTime < despawnTime)
    {
      elapsedTime += Time.deltaTime;
      yield return null;
    }

    Destroy(shell);
  }
}