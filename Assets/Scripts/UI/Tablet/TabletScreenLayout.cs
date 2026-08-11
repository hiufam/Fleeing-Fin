using TMPro;
using UnityEngine;

public class TabletScreenLayout : MonoBehaviour, IObserver
{
  public ToggleButtonsGroup toggleButtonsGroup;
  public TabletAppScreenLayout screenLayout;
  public TextMeshProUGUI screenHeaderTitle;
  
  void Start()
  {
    toggleButtonsGroup.Attach(this);
  }

  public void ObserserUpdate(IObserverableSubject subject)
  {
    ToggleButtonsGroup toggleButtonsGroup = (ToggleButtonsGroup)subject;
    int activeIndex = toggleButtonsGroup.activeIndex;

    if (activeIndex == -1)
    {
      screenLayout.gameObject.SetActive(false);
    }
    else
    {
      screenLayout.gameObject.SetActive(true);
      GameObject toggleElement = toggleButtonsGroup.toggleButtons[activeIndex].toggleElement;

      if (toggleElement.TryGetComponent(out TabletAppScreen tabletAppScreen))
      {
        screenHeaderTitle.text = tabletAppScreen.screenTitle;
      }
    }
  }
}
