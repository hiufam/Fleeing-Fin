using UnityEngine;

public class PackedPowderShell : Skill
{
  private Player player;

  public override SkillType SkillType { get => SkillType.PackedPowderShell; }
  
  public void Initialize(Player player)
  {
    this.player = player;
  }

  public override void Activate()
  {
    base.Activate();

    if (player && player.shotgun) 
      player.shotgun.knockbackForce = 1000f;
  }

  public override void Deactivate()
  {
    base.Deactivate();

    if (player && player.shotgun) 
      player.shotgun.knockbackForce = 750;
  }
}
