using UnityEngine;

public class PenguinIdleState : State
{
  private Penguin penguin;
  private float idleTimer;
  private float idleMaxTime;
  private Animator animator;

  public PenguinIdleState(Penguin penguin)
  {
    this.penguin = penguin;
    
    animator = penguin.animator;
  }

  public override void OnEnter()
  {
    if (!penguin.gameObject.activeSelf) return;

    idleMaxTime = Random.Range(penguin.idleTime.x, penguin.idleTime.y);
    animator.Play(Penguin.PenguinIdleHash);
    idleTimer = 0f;
  }

  public override void OnExist()
  {
  }

  public override void OnFixedUpdate()
  {
    base.OnFixedUpdate();
    UpdateIdleTimer();
  }

  private void UpdateIdleTimer()
  {
    idleTimer += Time.deltaTime;

    if (idleTimer > idleMaxTime)
    {
      idleTimer = 0f;
      stateContext.TransitionTo(penguin.wanderState);
    }
  }
}
