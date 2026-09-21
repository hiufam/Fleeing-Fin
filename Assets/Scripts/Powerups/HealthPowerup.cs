using UnityEngine;

public class HealthPowerup : Powerup
{
  [Header("Particles")]
  [SerializeField] private ParticleSystem heartParticles;

  public override ObjectType Type => ObjectType.HealthPowerup;

  public override PowerupType PowerupType => PowerupType.HealthPowerup;

  private ParticleSystem heartParticlesInstance;


  void Awake()
  {
  }

  void OnTriggerEnter2D(Collider2D collision)
  {
    GameObject go = collision.gameObject;
    if (go.TryGetComponent(out Player player))
    {
      gameObject.SetActive(false);

      SpawnHeartParticles();
      player.PlayPickupItemSound();

      if (go.TryGetComponent(out HealthComponent healthComponent))
      {
        healthComponent.AffectHealth(+1);
      }

      if (Chunk != null)
      {
        RemoveFromPool();
        RemoveFromChunk();
      }
    }
  }

  private void SpawnHeartParticles()
  {
    heartParticlesInstance = Instantiate(heartParticles, transform.position, Quaternion.identity);
  }
}