public class AdditionalShields : Skill
{
  public override SkillType SkillType { get => SkillType.AdditionalShields; }

  public override void Activate()
  {
    if (!skillActivated)
    {
      skillActivated = true;

      if (TryGetComponent(out ShieldComponent shieldComponent))
      {
        shieldComponent.maxShield += 2;
      }
    }
  }

  public override void Deactivate()
  {
    if (skillActivated)
    {
      skillActivated = false;

      if (TryGetComponent(out ShieldComponent shieldComponent))
      {
        shieldComponent.maxShield -= 2;
      }
    }
  }
}
