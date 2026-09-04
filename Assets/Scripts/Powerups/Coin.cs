using System;
using UnityEngine;

public class Coin : Powerup
{
  [Header("Particles")]
  [SerializeField] private ParticleSystem coinParticles;
  
  [Header("Components")]
  [SerializeField] private SimpleAnimator simpleAnimator;

  public Action onCollected;

  private int totalFrames;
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
    if (coinMagnetField != null)
    {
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

  public void MagnetSet(CoinMagnetField field)
  {
    if (coinMagnetField != null) return;
    coinMagnetField = field;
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
    if (go.layer == 3)
    {
      gameObject.SetActive(false);
      onCollected?.Invoke();

      SpawnCoinParticles();
      
      gameManager.ChangeCoinCount(+1);

      if (Chunk != null)
      {
        RemoveFromPool();
        RemoveFromChunk();
      }
    }
  }

  private void SpawnCoinParticles()
  {
    coinParticlesInstance = Instantiate(coinParticles, transform.position, Quaternion.identity);
  }
}
