using UnityEngine;
using UnityEngine.Pool;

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
  public bool skillActivated = false; 

  public virtual SkillType SkillType {get;} 

  public virtual void Activate()
  {
    skillActivated = true;
  }
  public virtual void Deactivate()
  {
    skillActivated = false;
  }
}
