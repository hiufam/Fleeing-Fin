using UnityEngine;

public class Tablet : MonoBehaviour
{
  private static readonly int EnableHash = Animator.StringToHash("Enable");
  private static readonly int DisableHash = Animator.StringToHash("Disable");

  public GameObject background;

  private Animator animator;

  void Awake()
  {
    animator = GetComponent<Animator>();
  }

  public void Open()
  {
    background.SetActive(true);
    animator.ResetTrigger(DisableHash);
    animator.SetTrigger(EnableHash);
  }  

  public void Close()
  {
    background.SetActive(false);
    animator.ResetTrigger(EnableHash);
    animator.SetTrigger(DisableHash);
  }
}
