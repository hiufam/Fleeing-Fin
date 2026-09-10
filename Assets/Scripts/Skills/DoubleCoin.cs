public class DoubleCoin : Skill
{
  private Player player;

  public override SkillType SkillType { get => SkillType.DoubleCoin; }
  
  public void Initialize(Player player)
  {
    this.player = player;
  }

  public override void Activate()
  {
    base.Activate();

    player.doubleCoinWhenCollect = true;
  }

  public override void Deactivate()
  {
    base.Deactivate();

    player.doubleCoinWhenCollect = false;
  }
}
