using System.Collections;
using UnityEngine;

public class PlayerShockedState : State
{
  private Player player;

  public PlayerShockedState(Player player)
  {
    this.player = player;
  }

  public override void OnEnter()
  {
    if (player.TryGetComponent(out SpriteRenderer spriteRenderer))
    {
      spriteRenderer.sprite = player.shockedSprite;      
    }

    if (player.ragdoll.TryGetComponent(out SpriteRenderer ragDdollSpriteRenderer))
    {
      ragDdollSpriteRenderer.sprite = player.shockedSprite;      
    }  
  }

  public override void OnExist()
  {
  }
}
