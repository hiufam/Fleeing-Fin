using System;
using UnityEngine;

public class Coin : Powerup
{
  [Header("Particles")]
  [SerializeField] private ParticleSystem coinParticles;
  
  [Header("Components")]
  [SerializeField] private SimpleAnimator simpleAnimator;

  public override ObjectType Type => ObjectType.Coin;
  public override PowerupType PowerupType => PowerupType.Coin;
  public Action onCollected;

  private int totalFrames;
  private ParticleSystem coinParticlesInstance;

  void Awake()
  {
    totalFrames = simpleAnimator.frames.Length;
  }

  public void SetupAnimator(int posX)
  {
    simpleAnimator.ResetAndPlay(Mathf.Abs(posX) % (totalFrames - 1));
  }

  void OnTriggerEnter2D(Collider2D collision)
  {
    GameObject go = collision.gameObject;
    if (go.layer == 3)
    {
      gameObject.SetActive(false);
      onCollected?.Invoke();
      SpawnCoinParticles();
      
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
