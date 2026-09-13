using UnityEngine;

public class PaidDemolition : Skill
{
  public override SkillType SkillType { get => SkillType.PaidDemolition; }
  
  private Player player;
  private GameManager gameManager;
  private GameObject coinCoffer;

  private void Start()
  {
    gameManager = GameManager.Instance;
  }

  private void OnDisable()
  {
    if (coinCoffer != null)
    {
      coinCoffer.SetActive(false);
    }
  }

  private void OnEnable()
  {
    if (coinCoffer != null)
    {
      coinCoffer.SetActive(true);
    }
  }
  
  public void Initialize(Player player)
  {
    this.player = player;
  }

  public override void Activate()
  {
    base.Activate();

    coinCoffer = new GameObject("Coin Coffer");
    coinCoffer.transform.SetParent(player.transform);
    coinCoffer.transform.localPosition = Vector2.zero;

    gameManager.coinCoffer = coinCoffer;
    gameManager.gainCoinWhenDestroy = true;
  }

  public override void Deactivate()
  {
    base.Deactivate();

    if (coinCoffer != null)
      Destroy(coinCoffer.gameObject);

    gameManager.coinCoffer = null;
    gameManager.gainCoinWhenDestroy = false;
  }
}
