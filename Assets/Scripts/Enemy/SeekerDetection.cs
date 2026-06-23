using UnityEngine;

public class SeekerDectection : MonoBehaviour
{
  public Seeker seeker;

  void OnTriggerEnter2D(Collider2D collision)
  {
    // Check if collider is from player
    if (collision.gameObject.layer == 3)
    {
      seeker.player = collision.gameObject.GetComponent<Player>();
      seeker.detectionOutline.SetColor(Color.red);
      seeker.stateContext.TransitionTo(seeker.seekingState);
    }
  }

  void OnTriggerExit2D(Collider2D collision)
  {
    if (collision.gameObject.layer == 3)
    {
      seeker.player = null;
      seeker.detectionOutline.SetColor(Color.yellow);
      seeker.stateContext.TransitionTo(seeker.idleState);
    }
  }
}
