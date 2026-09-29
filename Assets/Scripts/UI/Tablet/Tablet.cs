using UnityEngine;

public class Tablet : MonoBehaviour
{
  private static readonly int EnableHash = Animator.StringToHash("Enable");
  private static readonly int DisableHash = Animator.StringToHash("Disable");

  [Header("UI")]
  public ScreenBackground background;
  public ToggleButtonsGroup toggleButtonsGroup;

  [Header("UI - Modal")]
  public ModalContext modalContext;

  private Animator animator;

  private void Awake()
  {
    animator = GetComponent<Animator>();
  }

  private void Start()
  {
    foreach (var toggleButton in toggleButtonsGroup.toggleButtons)
    {
      toggleButton.button.OnPressEvent += () => ModalContext.CloseAll();
    }
  }

  public void Open(string tab = "inventory")
  {
    animator.ResetTrigger(DisableHash);
    animator.SetTrigger(EnableHash);

    ToggleButton tb = null;

    switch (tab)
    {
      case "inventory":
        tb = toggleButtonsGroup.FindButton("inventory");
        break;

      case "shop":
        tb = toggleButtonsGroup.FindButton("shop");
        break;

      default:
        break;
    }

    if (tb != null && !tb.isActive) tb.button.OnPress();

    background.Enable();
  }  

  public void Close()
  {
    animator.ResetTrigger(EnableHash);
    animator.SetTrigger(DisableHash);

    background.Disable();
  }
}
