public class AdditionalShields : Skill
{
  public override SkillType SkillType { get => SkillType.AdditionalShields; }

  public override void Activate()
  {
    if (!skillActivated)
    {
      if (TryGetComponent(out ShieldComponent shieldComponent))
      {
        shieldComponent.maxShield += 2;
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
        shieldComponent.maxShield -= 2;
      }
    }

    base.Deactivate();
  }
}
