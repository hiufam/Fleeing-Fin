using UnityEngine;
using UnityEngine.UI;

public class ScreenBackground : MonoBehaviour
{
  private static readonly int EnableHash = Animator.StringToHash("Enable");
  private static readonly int DisableHash = Animator.StringToHash("Disable");
  private Animator animator;
  private Image image;

  private void Awake()
  {
    animator = GetComponent<Animator>();
    image = GetComponent<Image>();
  }

  public void Enable()
  {
    animator.ResetTrigger(DisableHash);
    animator.SetTrigger(EnableHash);

    image.raycastTarget = true;
    gameObject.layer = 5; // Default
  }

  public void Disable()
  {
    animator.ResetTrigger(EnableHash);
    animator.SetTrigger(DisableHash);

    image.raycastTarget = false;
    gameObject.layer = 0; // UI
  }
}