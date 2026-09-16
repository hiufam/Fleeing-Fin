public class AdditionalHearts : Skill
{
  public override SkillType SkillType { get => SkillType.AdditionalHearts; }

  public override void Activate()
  {
    if (!skillActivated)
    {
      if (TryGetComponent(out HealthComponent healthComponent))
      {
        healthComponent.maxHealth += 2;
        healthComponent.SetHealth(healthComponent.maxHealth);
      }
    }

    base.Activate();
  }

  public override void Deactivate()
  {
    if (skillActivated)
    {
      if (TryGetComponent(out HealthComponent healthComponent))
      {
        healthComponent.maxHealth -= 2;
        healthComponent.SetHealth(healthComponent.maxHealth);
      }
    }

    base.Deactivate();
  }
}
