using UnityEngine;

public class SlowFalling : Skill
{
  private Player player;

  public override SkillType SkillType { get => SkillType.SlowFalling; }
  
  public void Initialize(Player player)
  {
    this.player = player;
  }

  public override void Activate()
  {
    base.Activate();

    if (player.TryGetComponent(out Rigidbody2D rb))
    {
      rb.gravityScale = 1.0f;
    }
  }

  public override void Deactivate()
  {
    base.Deactivate();

    if (player.TryGetComponent(out Rigidbody2D rb))
    {
      rb.gravityScale = 1.5f;
    }
  }
}
