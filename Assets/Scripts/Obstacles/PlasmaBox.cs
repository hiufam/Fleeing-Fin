using UnityEngine;

public class PlasmaBox : MonoBehaviour
{
  public bool isDisabled = false;
  private HealthComponent healthComponent;

  void Awake()
  {
    healthComponent = GetComponent<HealthComponent>();
    healthComponent.OnNoHealth += () => Disable();
  }

  void Update()
  {
  }

  public void Disable()
  {
    isDisabled = true;
    GetComponent<Collider2D>().enabled = false;
  }
}
