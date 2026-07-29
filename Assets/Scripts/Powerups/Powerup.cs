using UnityEngine;

public enum PowerupType
{
  GeneticPowerup,
  HealthPowerup,
  Coin,
  CoinBundle,
  ShieldPowerup,
  ShockwavePowerup,
}

public abstract class Powerup : ChunkObject
{
  public override ObjectType Type => ObjectType.Powerup;
  public abstract PowerupType PowerupType { get; } 

  public override object GetData()
  {
    return new () {};
  }

  public override void LoadData(object data)
  {
  }

  public override void LoadInitScriptableData(object data)
  {
  }
}
