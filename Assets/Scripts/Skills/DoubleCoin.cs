public class DoubleCoin : Skill
{
  private Player player;

  public override SkillType SkillType { get => SkillType.DoubleCoin; }
  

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

    gameManager.doubleCoinWhenCollect = true;
  }

  public override void Deactivate()
  {
    base.Deactivate();

    gameManager.doubleCoinWhenCollect = false;
  }
}
