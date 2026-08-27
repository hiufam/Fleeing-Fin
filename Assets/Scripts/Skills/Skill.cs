using UnityEngine;

public enum SkillType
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
  public SkillType skillType; 
  public Sprite icon;
}
