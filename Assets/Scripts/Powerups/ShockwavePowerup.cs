using UnityEngine;

public class ShockwavePowerup : Powerup
{
  [Header("Particles")]
  [SerializeField] private ParticleSystem shockwaveParticles;

  public override ObjectType Type => ObjectType.ShockwavePowerup;

  public override PowerupType PowerupType => PowerupType.ShockwavePowerup;

  private ParticleSystem powerupParticlesInstance;

  void OnTriggerEnter2D(Collider2D collision)
  {
    GameObject go = collision.gameObject;
    if (go.layer == 3 && go.TryGetComponent(out Player player))
    {
      player.shockwave.CallShockWave();
      SpawnPowerupParticles();

      if (Chunk != null)
      {
        RemoveFromPool();
        RemoveFromChunk();
      }
    }
  }

  private void SpawnPowerupParticles()
  {
    powerupParticlesInstance = Instantiate(shockwaveParticles, transform.position, Quaternion.identity);
  }
}
