using UnityEngine;

public class SpikeShieldS : Skill
{
  public float chance = 0.2f;
  public override SkillType SkillType { get => SkillType.SpikeShield; }
  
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
    
    gameManager.spikeShieldChance = true;
    
    if (player.TryGetComponent(out ShieldComponent shieldComponent))
    {
      shieldComponent.OnShieldGain += OnGainShield;
    }
  }

  public override void Deactivate()
  {
    base.Deactivate();

    gameManager.spikeShieldChance = false;
  
    if (player.TryGetComponent(out ShieldComponent shieldComponent))
    {
      shieldComponent.OnShieldGain -= OnGainShield;
    }
  }

  private void OnGainShield()
  {
    float spikeShieldChance = Random.value;
    
    if (spikeShieldChance < chance)
    {
      player.altWeapon.Use(Vector2.zero);  
    }
  }
}
