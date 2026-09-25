using UnityEngine;

public class SeekerDectection : MonoBehaviour
{
  public Seeker seeker;

  private void OnDisable()
  {
    seeker.timerFlash.StopTimerFlash();
  }

  void OnTriggerEnter2D(Collider2D collision)
  {
    // Check if collider is from player
    if (collision.gameObject.layer == 3 && seeker.gameObject.activeSelf)
    {
      seeker.player = collision.gameObject.GetComponent<Player>();
      seeker.detectionOutline.SetColor(Color.red);
      seeker.stateContext.TransitionTo(seeker.seekingState);

      seeker.Beep();

      seeker.timerFlash.CallTimerFlash(
        isLoop: true, 
        loopCount: -1,
        flashTimeLoopModifier: -0.2f,
        maxFlashTime: 1f,
        minFlashTime: 0.25f,
        onFlashFinished: seeker.Beep
      );
    }
  }

  void OnTriggerExit2D(Collider2D collision)
  {
    if (collision.gameObject.layer == 3)
    {
      seeker.player = null;
      seeker.detectionOutline.SetColor(Color.yellow);
      seeker.stateContext.TransitionTo(seeker.idleState);

      seeker.timerFlash.StopTimerFlash();
      seeker.ResetAttack();
    }
  }
}
