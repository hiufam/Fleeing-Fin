using System.Linq.Expressions;
using UnityEngine;

public class DamageNuke : Skill
{
  public float occurrenceChance = 0.5f;
  
  public override SkillType SkillType { get => SkillType.DamageNuke; }

  private Player player;

  public void Initialize(Player player)
  {
    this.player = player;
  }

  public override void Activate()
  {
    base.Activate();

    if (player.TryGetComponent(out HealthComponent healthComponent))
    {
      healthComponent.OnHealthLose += AttachFunc;
    }

    if (player.TryGetComponent(out ShieldComponent shieldComponent))
    {
      shieldComponent.OnShieldLose += AttachFuncDefend;
    }
  }

  public override void Deactivate()
  {
    base.Deactivate();

    if (player.TryGetComponent(out HealthComponent healthComponent))
    {
      healthComponent.OnHealthLose -= AttachFunc;
    }
 
    if (player.TryGetComponent(out ShieldComponent shieldComponent))
    {
      shieldComponent.OnShieldLose -= AttachFuncDefend;
    }
  }

  private void AttachFunc(GameObject go)
  {
    if (player.TryGetComponent(out HealthComponent hcp) && hcp.health > 1)
    {
      float chance = Random.value;
      
      if (chance <= occurrenceChance)
        player.shockwave.CallShockWave();
    }
  }

  private void AttachFuncDefend(GameObject go)
  {
    if (player.TryGetComponent(out ShieldComponent scp) && scp.shield > 0)
    {
      float chance = Random.value;
      
      if (chance <= occurrenceChance)
        player.shockwave.CallShockWave();
    } 
  }
}
