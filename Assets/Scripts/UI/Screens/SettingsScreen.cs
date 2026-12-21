using UnityEngine;
using UnityEngine.UI;

public class SettingsScreen : MonoBehaviour
{
  private static readonly int EnableHash = Animator.StringToHash("Enable");
  private static readonly int DisableHash = Animator.StringToHash("Disable");
  
  public ScreenBackground screenBackground;
  public Scrollbar scrollbar;

  private Animator animator;

  private void Start()
  {
    scrollbar.value = 1;
  }

  private void Awake()
  {
    animator = GetComponent<Animator>();
  }

  public void Enable()
  {
    animator.ResetTrigger(DisableHash);
    animator.SetTrigger(EnableHash);
    

    if (GameManager.Instance.gameStart)
      GameManager.Instance.PauseGame();
    else
      screenBackground.Enable();
  }

  public void Disable()
  {
    animator.ResetTrigger(EnableHash);
    animator.SetTrigger(DisableHash);

    if (!GameManager.Instance.gameStart)
      screenBackground.Disable();
  }
}
