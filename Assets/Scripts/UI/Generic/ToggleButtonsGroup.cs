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

[Serializable]
public class ToggleButton
{
  public string uniqueName;
  public bool isActive;
  public Button button;
  public GameObject toggleElement;
}

public class ToggleButtonsGroup : MonoBehaviour, IObserverableSubject
{
  public int activeIndex = -1;
  public ToggleButton[] toggleButtons;
  public List<IObserver> observers = new();
  
  private ToggleButtonElement[] toggleButtonsElement;

  void Start()
  {
    toggleButtonsElement = new ToggleButtonElement[toggleButtons.Length];
    int index = 0;
   
    foreach (var toggleButton in toggleButtons)
    {      
      toggleButtonsElement[index] = new ToggleButtonElement()
      {
        index = index,
        button = toggleButton.button,
      };
      
      index++;
    }

    foreach (var toggleButton in toggleButtonsElement)
    {
      toggleButton.button.OnPressEvent += () => OnToggleButtonPress(toggleButton.index);
    }
  }

  public ToggleButton FindButton(string name)
  {
    return Array.Find(toggleButtons, (i) => i.uniqueName == name);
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
      toggleButtons[index].toggleElement.SetActive(true);
      toggleButtons[index].isActive = true;
    }

    for (int i = 0; i < toggleButtons.Length; i++)
    {
      if (i != activeIndex)
      {
        toggleButtons[i].button.OnDefault();
        toggleButtons[i].toggleElement.SetActive(false);
        toggleButtons[i].isActive = false;
      }
    }

    Notify();  
  }
}
