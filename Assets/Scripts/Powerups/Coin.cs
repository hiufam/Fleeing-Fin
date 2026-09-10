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
  private bool isBeingPulled = false;
  private int indexInBundle = -1;
  private ParticleSystem coinParticlesInstance;
  private GameManager gameManager;
  private CoinMagnetField coinMagnetField =  null;
  private Vector2 direction;

  public override ObjectType Type => ObjectType.Coin;
  public override PowerupType PowerupType => PowerupType.Coin;

  void Awake()
  {
    gameManager = GameManager.Instance;

    totalFrames = simpleAnimator.frames.Length;
  }

  private void FixedUpdate()
  {
    if (coinMagnetField != null && isBeingPulled)
    {
      if (!coinMagnetField.gameObject.activeSelf)
      {
        isBeingPulled = false;
        RemoveFromPool();
      } 

      MoveToMagnet();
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
  public void MagnetSet(CoinMagnetField field)
  {
    if (coinMagnetField != null) return;

    coinMagnetField = field;
    isBeingPulled = true;

    RemoveFromBundle();
    RemoveFromChunk();
  }

  public void MoveToMagnet()
  {
    direction = (Vector2)(coinMagnetField.transform.position - transform.position).normalized;

    transform.position = coinMagnetField.pullForce * Time.deltaTime * direction + (Vector2)transform.position;  
  }

  public void SetupAnimator(int posX)
  {
    simpleAnimator.ResetAndPlay(Mathf.Abs(posX) % (totalFrames - 1));
  }

  public override void EnableChunkObject()
  {
    base.EnableChunkObject();

    coinMagnetField = null;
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
      
      int coinCount = player.doubleCoinWhenCollect ? 2 : 1;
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
