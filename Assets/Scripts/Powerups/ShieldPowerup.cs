using UnityEngine;

public class ShieldPowerup : Powerup
{
  [Header("Particles")]
  [SerializeField] private ParticleSystem shieldParticles;

  public override ObjectType Type => ObjectType.ShieldPowerup;

  public override PowerupType PowerupType => PowerupType.ShieldPowerup;

  private ParticleSystem shieldParticlesInstance;

  void OnTriggerEnter2D(Collider2D collision)
  {
    GameObject go = collision.gameObject;
    if (go.TryGetComponent(out Player player))
    {
      gameObject.SetActive(false);

      SpawnShieldParticles();
      player.PlayPickupItemSound();

      if (go.TryGetComponent(out ShieldComponent shieldComponent))
      {
        shieldComponent.AffectShield(+1);
      }

      if (Chunk != null)
      {
        RemoveFromPool();
        RemoveFromChunk();
      }
    }
  }

  private void SpawnShieldParticles()
  {
    shieldParticlesInstance = Instantiate(shieldParticles, transform.position, Quaternion.identity);
  }
}
