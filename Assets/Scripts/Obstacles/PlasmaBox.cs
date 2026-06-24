using UnityEngine;

public class PlasmaBox : MonoBehaviour
{
  public bool isDisabled = false;
  private HealthComponent healthComponent;
  private DamageFlash damageFlash;

  void Awake()
  {
    healthComponent = GetComponent<HealthComponent>();
    damageFlash = GetComponent<DamageFlash>();

    healthComponent.OnNoHealth += () => Disable();
    healthComponent.OnTakeDamage = () =>
    {
      damageFlash.CallDamageFlash(); 
    };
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
