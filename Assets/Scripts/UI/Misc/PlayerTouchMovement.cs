using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem.EnhancedTouch;

using ETouch = UnityEngine.InputSystem.EnhancedTouch;

public class PlayerTouchMovement : MonoBehaviour
{
  [SerializeField] private Vector2 joystickSize = new Vector2(300, 300);
  [SerializeField] FloatingJoystick joystick;
  
  public Vector2 movementAmount;
  public Finger movementFinger;
  public bool isMove = false;

  private void OnEnable()
  {
    EnhancedTouchSupport.Enable();
    ETouch.Touch.onFingerDown += HandleFingerDown;
    ETouch.Touch.onFingerUp += HandleFingerUp;
    ETouch.Touch.onFingerMove += HandleFingerMove;
  }

  private void OnDisable()
  {
    ETouch.Touch.onFingerDown -= HandleFingerDown;
    ETouch.Touch.onFingerUp -= HandleFingerUp;
    ETouch.Touch.onFingerMove -= HandleFingerMove;
    EnhancedTouchSupport.Disable();
  }

  private void HandleFingerDown(Finger touchedFinger)
  {
    if (movementFinger == null && touchedFinger.screenPosition.x <= Screen.width / 2f)
    {
      movementFinger = touchedFinger;
      movementAmount = Vector2.zero;

      joystick.gameObject.SetActive(true);
      joystick.rectTransform.sizeDelta = joystickSize;
      joystick.rectTransform.anchoredPosition = ClampPosition(touchedFinger.screenPosition);
    }
  }

  private void HandleFingerUp(Finger uppedFinger)
  {
    if (uppedFinger == movementFinger)
    {
      isMove = false;
      movementFinger = null;

      joystick.knob.anchoredPosition = Vector2.zero;
      joystick.gameObject.SetActive(false);

      movementAmount = Vector2.zero;
    }
  }

  private void HandleFingerMove(Finger movedFinger)
  {
    if (movedFinger == movementFinger)
    {
      isMove = true;

      Vector2 knobPos;
      float maxMovement = joystickSize.x / 2f;

      ETouch.Touch currentTouch = movedFinger.currentTouch;

      if (Vector2.Distance(currentTouch.screenPosition, joystick.rectTransform.anchoredPosition) > maxMovement)
      {
        knobPos = (currentTouch.screenPosition - joystick.rectTransform.anchoredPosition).normalized * maxMovement;
      }
      else
      {
        knobPos = currentTouch.screenPosition - joystick.rectTransform.anchoredPosition;
      }

      joystick.knob.anchoredPosition = knobPos;
      movementAmount = knobPos / maxMovement;
    }
  }

  private Vector2 ClampPosition(Vector2 startPos)
  {
    if (startPos.x < joystickSize.x / 2) startPos.x = joystickSize.x / 2;
    if (startPos.y < joystickSize.y / 2) startPos.y = joystickSize.y / 2;
    else if (startPos.y > Screen.height - joystickSize.y / 2)
    {
      startPos.y = Screen.height - joystickSize.y / 2; 
    }

    return startPos;
  }
}
