public class DestructiveBullet : Skill
{
  private Player player;

  public override SkillType SkillType { get => SkillType.DestructiveBullet; }

  public void Initialize(Player player)
  {
    this.player = player;
  }

  public override void Activate()
  {
    player.dealDamageWithShotgun = true;
    base.Activate();
  }

  public override void Deactivate()
  {
    player.dealDamageWithShotgun = false;
    base.Deactivate();
  }
}
