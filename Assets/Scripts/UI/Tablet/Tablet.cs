using UnityEngine;

public class Tablet : MonoBehaviour
{
  private static readonly int EnableHash = Animator.StringToHash("Enable");
  private static readonly int DisableHash = Animator.StringToHash("Disable");

  public ScreenBackground background;

  private Animator animator;

  void Awake()
  {
    animator = GetComponent<Animator>();
  }

  public void Open()
  {
    animator.ResetTrigger(DisableHash);
    animator.SetTrigger(EnableHash);

    background.Enable();
  }  

  public void Close()
  {
    animator.ResetTrigger(EnableHash);
    animator.SetTrigger(DisableHash);

    background.Disable();
  }
}
