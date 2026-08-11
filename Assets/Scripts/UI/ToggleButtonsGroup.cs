using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public struct ToggleButtonElement
{
  public int index;
  public Button button;
}

public class ToggleButtonsGroup : MonoBehaviour, IObserverableSubject
{
  public int activeIndex = -1;
  public Button[] buttons;
  public List<IObserver> observers = new();
  
  private ToggleButtonElement[] toggleButtons;

  void Start()
  {
    toggleButtons = new ToggleButtonElement[buttons.Length];
    int index = 0;
   
    foreach (var button in buttons)
    {      
      toggleButtons[index] = new ToggleButtonElement()
      {
        index = index,
        button = button,
      };
      
      Attach(button);    
      index++;
    }

    foreach (var toggleButton in toggleButtons)
    {
      toggleButton.button.OnPressEvent = () => OnToggleButtonPress(toggleButton.index);
    }
  }

  public void Attach(IObserver observer)
  {
    observers.Add(observer);
  }

  public void Detach(IObserver observer)
  {
    observers.Remove(observer);
  }
  public void Notify()
  {
    foreach (var observer in observers)
    {
      observer.ObserserUpdate(this);
    }
  }

  private void OnToggleButtonPress(int index)
  {
    if (index == activeIndex)
    {
      activeIndex = -1;
    } 
    else
    {
      activeIndex = index;
    }

    for (int i = 0; i < buttons.Length; i++)
    {
      if (i != activeIndex)
      {
        buttons[i].OnDefault();
      }
    }

    Notify();  
  }
}
