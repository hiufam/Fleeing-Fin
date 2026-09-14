using UnityEditor.Rendering;
using UnityEngine;

public class SuperShotgun : Skill
{
  public override SkillType SkillType { get => SkillType.SuperShotgun; }
 
  private Shotgun shotgunPrefab; 
  private Shotgun shotgun;
  private Player player;
  private GameObject arm;
  private GameObject hand;
  
  private void Start()
  {
    shotgunPrefab = GameManager.Instance.superShotgunPrefab;
  }

  private void OnDisable()
  {
    if (arm != null)
      Destroy(arm);
  } 

  public void Initialize(Player player)
  {
    this.player = player;
  }


  public override void Activate()
  {
    base.Activate();

    if (shotgun == null)
    {
      arm = new GameObject("Arm");
      arm.transform.SetParent(player.transform);
      arm.transform.localPosition = Vector2.zero;

      CircleCollider2D detectionRange = arm.AddComponent<CircleCollider2D>();

      detectionRange.isTrigger = true;
      
      LayerMask enemyMask = LayerMask.GetMask("Enemy");
      detectionRange.includeLayers = enemyMask;
      detectionRange.excludeLayers = ~enemyMask;

      detectionRange.radius = 8f;

      hand = new GameObject("Hand");
      hand.transform.SetParent(arm.transform);
      hand.transform.localPosition = new Vector2(0.7f, 0);

      shotgun = Instantiate(shotgunPrefab, Vector2.zero, Quaternion.identity, hand.transform);
      shotgun.transform.localPosition = Vector2.zero;

      SuperShotgunDetector detector = arm.AddComponent<SuperShotgunDetector>();
      detector.Init(shotgun);
    }
  }

  public override void Deactivate()
  {
    base.Deactivate();

    if (arm != null)
      Destroy(arm);
  }
}
