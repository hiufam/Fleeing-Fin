using System;
using UnityEngine;

public class Button : MonoBehaviour, IObserver
{
  private static readonly int PressHash = Animator.StringToHash("Press");
  private static readonly int DefaultHash = Animator.StringToHash("Default");


  public Action OnPressEvent;
  public Action OnObserverNotified;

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

  public void ObserserUpdate(IObserverableSubject subject)
  {
    OnObserverNotified?.Invoke();
  }
}
