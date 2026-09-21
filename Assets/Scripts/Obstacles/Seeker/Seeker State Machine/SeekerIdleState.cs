using UnityEngine;

public class SeekerIdleState : State
{
  private Seeker seeker;

  public SeekerIdleState(Seeker seeker)
  {
    this.seeker = seeker;
  }

  public override void OnEnter()
  {
    // Debug.Log("idle");
  }

  public override void OnExist()
  {
  }
}
