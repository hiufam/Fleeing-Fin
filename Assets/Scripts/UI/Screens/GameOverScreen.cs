using UnityEngine;

public class GameOverScreen : MonoBehaviour
{
  private static readonly int EnableHash = Animator.StringToHash("Enable");
  private static readonly int DisableHash = Animator.StringToHash("Disable");
  
  public ScreenBackground screenBackground;

  private Animator animator;

  private void Awake()
  {
    animator = GetComponent<Animator>();
  }

  public void Enable()
  {
    animator.ResetTrigger(DisableHash);
    animator.SetTrigger(EnableHash);
    
    screenBackground.Enable();
  }

  public void Disable()
  {
    animator.ResetTrigger(EnableHash);
    animator.SetTrigger(DisableHash);

    screenBackground.Disable();
  }
}
