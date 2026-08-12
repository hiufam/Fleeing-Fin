using UnityEngine;

public enum SkilType
{
  AdditionalHearts,
  AdditionalShields,
  CheckpointShield,
  CoinMagnet,
  DestructiveBullet,
  DamageNuke,
  DoubleCoin,
  EMPField,
  RocketJammer,
  SlowFalling,
}

public class Skill : MonoBehaviour
{
  public SkilType skillType; 
  public Sprite icon;
}
