using UnityEngine;

[RequireComponent(typeof(Animator))]
public class StatContainer : MonoBehaviour
{
  private static readonly int EnableHash = Animator.StringToHash("Enable");
  private static readonly int DisableHash = Animator.StringToHash("Disable");
  private Animator animator;

  private void Awake()
  {
    animator = GetComponent<Animator>();
  }

  public void Enable()
  {
    animator.ResetTrigger(DisableHash);
    animator.SetTrigger(EnableHash);
  }

  public void Disable()
  {
    animator.ResetTrigger(EnableHash);
    animator.SetTrigger(DisableHash);
  }
}
