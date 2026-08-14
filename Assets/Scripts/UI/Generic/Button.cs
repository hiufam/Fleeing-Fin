using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class Button : MonoBehaviour
{
  private static readonly int PressHash = Animator.StringToHash("Press");
  private static readonly int DefaultHash = Animator.StringToHash("Default");


  public Action OnPressEvent;

  private Animator animator;

  void Awake()
  {
    animator = GetComponent<Animator>();
  }

  public void OnPress()
  {
    animator.ResetTrigger(DefaultHash);
    animator.SetTrigger(PressHash);

    OnPressEvent?.Invoke();
  }

  public void OnDefault()
  {
    animator.ResetTrigger(PressHash);
    animator.SetTrigger(DefaultHash);
  }
}
