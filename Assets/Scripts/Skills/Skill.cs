using UnityEngine;
using UnityEngine.Pool;

// BIG WARNING: This is very prone to mistake if mismatched id (Recommendation, make a dic)
public enum SkillType
{
  AdditionalHearts,
  AdditionalShields,
  CheckpointShield,
  CoinMagnet,
  DamageNuke,
  DestructiveBullet,
  DoubleCoin,
  EMPField,
  RocketJammer,
  SlowFalling,
  Fishmael,
  DeepseaHuntressHeadpiece,
  PaidDemolition,
  PackedPowderShell,
  SpikeShield,
  SuperShotgun,
  InvulnerabilityExtender,
  LifeSteal,
}

public class Skill : MonoBehaviour
{
  public bool skillActivated = false; 

  public virtual SkillType SkillType {get;} 

  public virtual void Activate()
  {
    if (skillActivated)
    {
      Debug.Log("Skill " + SkillType + " is already activated");
      return;
    }
 
    skillActivated = true;
  }
  public virtual void Deactivate()
  {
    if (!skillActivated)
    {
      Debug.Log("Skill " + SkillType + " is already deactivated");
      return;
    } 
    skillActivated = false;
  }
}
