public class DeepseaHuntressHeadpiece : Skill
{
  public override SkillType SkillType { get => SkillType.DeepseaHuntressHeadpiece; }

  public override void Activate()
  {
    base.Activate();
  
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

  public override void Deactivate()
  {
    base.Deactivate();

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
}
