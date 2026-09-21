using UnityEngine;

public class PlayerMoveState : State
{
  private Player player;

  public PlayerMoveState(Player player)
  {
    this.player = player;
  }

  public override void OnEnter()
  {
    if (player.TryGetComponent(out SpriteRenderer spriteRenderer))
    {
      spriteRenderer.sprite = player.moveSprite;      
    }
    
    if (player.ragdoll.TryGetComponent(out SpriteRenderer ragDdollSpriteRenderer))
    {
      ragDdollSpriteRenderer.sprite = player.moveSprite;      
    }  
  }

  public override void OnExist()
  {
  }
}
