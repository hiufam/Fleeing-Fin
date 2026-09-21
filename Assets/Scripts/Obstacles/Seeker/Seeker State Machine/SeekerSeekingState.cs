using UnityEngine;

public class SeekerSeekingState : State
{
  private Seeker seeker;

  public SeekerSeekingState(Seeker seeker)
  {
    this.seeker = seeker;
  }

  public override void OnEnter()
  {
    // Debug.Log("seeking");
  }

  public override void OnExist()
  {
  }
}
