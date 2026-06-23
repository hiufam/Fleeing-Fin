using UnityEngine;
using UnityEngine.UI;

public class ReloadCooldown : MonoBehaviour
{
  public Shotgun shotgun;
  private Slider slider;


  void Start()
  {
    slider = GetComponent<Slider>();

    shotgun.onReloading = (percentage) =>
    {
      SetSliderValue(percentage);
    };
  }

  public void SetSliderValue(float value)
  {
    slider.value = value;
  }
}