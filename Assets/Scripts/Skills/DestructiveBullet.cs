public class DestructiveBullet : Skill
{
  public override SkillType SkillType { get => SkillType.DestructiveBullet; }
  
  private Player player;
  private GameManager gameManager;

  private void Start()
  {
    gameManager = GameManager.Instance;
  }

  public void Initialize(Player player)
  {
    this.player = player;
  }

  public override void Activate()
  {
    base.Activate();

    gameManager.dealDamageWithShotgun = true;
  }

  public override void Deactivate()
  {
    base.Deactivate();

    gameManager.dealDamageWithShotgun = false;
  }
}
