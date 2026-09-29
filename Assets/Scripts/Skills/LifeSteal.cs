public class LifeSteal : Skill
{
  public float chance = 0.1f;
  public override SkillType SkillType { get => SkillType.LifeSteal; }
  
  private GameManager gameManager;

  private void Start()
  {
    gameManager = GameManager.Instance;
  }

  public override void Activate()
  {
    base.Activate();

    gameManager.gainHeartWhenDestroy = true;
    gameManager.heartOnDestroyChance = chance;
  }

  public override void Deactivate()
  {
    base.Deactivate();

    gameManager.gainHeartWhenDestroy = false;
    gameManager.heartOnDestroyChance = 0;
  }
}
