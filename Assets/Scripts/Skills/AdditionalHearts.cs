public class AdditionalHearts : Skill
{
  public override SkillType SkillType { get => SkillType.AdditionalHearts; }

  public override void Activate()
  {
    if (!skillActivated)
    {
      skillActivated = true;

      if (TryGetComponent(out HealthComponent healthComponent))
      {
        healthComponent.maxHealth += 2;
        healthComponent.SetHealth(healthComponent.maxHealth);
      }
    }
  }

  public override void Deactivate()
  {
    if (skillActivated)
    {
      skillActivated = false;

      if (TryGetComponent(out HealthComponent healthComponent))
      {
        healthComponent.maxHealth -= 2;
        healthComponent.SetHealth(healthComponent.maxHealth);
      }
    }
  }
}
