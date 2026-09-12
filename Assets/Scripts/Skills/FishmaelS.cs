using UnityEngine;

public class FishmaelS : Skill
{
  public Fishmael fishmaelPrefab; 

  public override SkillType SkillType { get => SkillType.Fishmael; }
  
  private Player player;
  private Fishmael fishmael;
  
  public void Initialize(Player player)
  {
    this.player = player;
  }

  public void Start()
  {
    fishmaelPrefab = GameManager.Instance.fishmaelPrefab;
    fishmaelPrefab.player = player;
  }

  public override void Activate()
  {
    base.Activate();
  
    fishmael = Instantiate(fishmaelPrefab, player.transform.position, Quaternion.identity);
  }

  public override void Deactivate()
  {
    base.Deactivate();

    if (fishmael != null)
      Destroy(fishmael.gameObject);
  }
}
