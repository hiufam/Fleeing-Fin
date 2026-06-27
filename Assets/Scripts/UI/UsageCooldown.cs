using UnityEngine;
using UnityEngine.UI;

public class UsageCooldown : MonoBehaviour
{
  public Weapon weapon;
  private Slider slider;

  void Start()
  {
    slider = GetComponent<Slider>();

    weapon.onReloading = (percentage) =>
    {
      SetSliderValue(percentage);
    };
  }

  public void SetSliderValue(float value)
  {
    slider.value = value;
  }
}