using System.Security.Cryptography;

public class DeepseaHuntressHeadpiece : Skill
{
  public override SkillType SkillType { get => SkillType.DeepseaHuntressHeadpiece; }

  public override void Activate()
  {
    if (!skillActivated)
    {
      if (TryGetComponent(out HealthComponent healthComponent))
      {
        healthComponent.maxHealth += 1;
        healthComponent.SetHealth(healthComponent.maxHealth);
      }

      if (TryGetComponent(out ShieldComponent shieldComponent))
      {
        shieldComponent.maxShield += 1;
      }
      
    }

    base.Activate();
  }

  public override void Deactivate()
  {
    if (skillActivated)
    {
      if (TryGetComponent(out ShieldComponent shieldComponent))
      {
        shieldComponent.maxShield -= 1;
      }

      if (TryGetComponent(out HealthComponent healthComponent))
      {
        healthComponent.maxHealth -= 1;
        healthComponent.SetHealth(healthComponent.maxHealth);
      }
    }

    base.Deactivate();
  }
}
