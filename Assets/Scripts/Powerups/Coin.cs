using System;
using UnityEngine;

public class Coin : Powerup
{
  [Header("Particles")]
  [SerializeField] private ParticleSystem coinParticles;
  
  [Header("Components")]
  [SerializeField] private SimpleAnimator simpleAnimator;

  public CoinBundle coinBundle;
  public Action onCollected;

  private int totalFrames;
  private float moveSpeed;
  private bool isBeingPulled = false;
  private int indexInBundle = -1;
  private ParticleSystem coinParticlesInstance;
  private GameManager gameManager;
  private CoinMagnetField coinMagnetField =  null;
  private Vector2 direction;
  private GameObject moveToTarget;

  public override ObjectType Type => ObjectType.Coin;
  public override PowerupType PowerupType => PowerupType.Coin;

  void Awake()
  {
    gameManager = GameManager.Instance;

    totalFrames = simpleAnimator.frames.Length;
  }

  private void FixedUpdate()
  {
    if (moveToTarget != null && isBeingPulled)
    {
      if (!moveToTarget.activeSelf)
      {
        isBeingPulled = false;
        RemoveFromPool();
      } 

      MoveToTarget(moveToTarget, moveSpeed);
    } 
  }

  void OnEnable()
  {
    EnableChunkObject();
  }

  void OnDisable()
  {
    DisableChunkObject();
  }

  public void BundleSet(CoinBundle bundle, int index)
  {
    coinBundle = bundle;
    indexInBundle = index;
  }

  public void RemoveFromBundle()
  {
    if (coinBundle != null)
    {
      transform.SetParent(null);
      coinBundle.RemoveFromBundle(indexInBundle);

      indexInBundle = -1;
    }
  }

  public void MoveToTargetSet(GameObject target, float moveSpeed = 30)
  {
    if (moveToTarget != null) return;

    moveToTarget = target;
    this.moveSpeed = moveSpeed;

    isBeingPulled = true;

    RemoveFromBundle();
    RemoveFromChunk();
  }

  public void MagnetSet(CoinMagnetField field)
  {
    if (coinMagnetField != null || moveToTarget != null) return;

    coinMagnetField = field;
    moveToTarget = field.gameObject;
    moveSpeed = field.pullForce;

    isBeingPulled = true;

    RemoveFromBundle();
    RemoveFromChunk();
  }

  public void MoveToTarget(GameObject target, float force)
  {
    direction = (Vector2)(target.transform.position - transform.position).normalized;

    transform.position = force * Time.deltaTime * direction + (Vector2)transform.position;  
  }

  public void SetupAnimator(int posX)
  {
    simpleAnimator.ResetAndPlay(Mathf.Abs(posX) % (totalFrames - 1));
  }

  public override void EnableChunkObject()
  {
    base.EnableChunkObject();

    coinMagnetField = null;
    moveToTarget = null;
    moveSpeed = 0f;
    isBeingPulled = false;
  }

  public override void LoadData(object data)
  {
    SetupAnimator((int)transform.position.x);
  }

  public override void LoadInitData(object data)
  {
    SetupAnimator((int)transform.position.x);
  }

  public override void DisableChunkObject()
  {
    base.DisableChunkObject();
  }

  void OnTriggerEnter2D(Collider2D collision)
  {
    GameObject go = collision.gameObject;
    if (go.TryGetComponent(out Player player))
    {
      onCollected?.Invoke();

      SpawnCoinParticles();
      player.PlayPickupCoinSound();
      
      int coinCount = gameManager.doubleCoinWhenCollect ? 2 : 1;
      gameManager.ChangeCoinCount(coinCount);
      
      if (coinBundle == null)
      {
        RemoveFromPool();
      }
      else
      {
        gameObject.SetActive(false);
      }
      
      RemoveFromChunk();      
    }
  }

  private void SpawnCoinParticles()
  {
    coinParticlesInstance = Instantiate(coinParticles, transform.position, Quaternion.identity);
  }
}
