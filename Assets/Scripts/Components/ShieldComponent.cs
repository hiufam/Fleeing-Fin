using System;
using UnityEngine;

public class ShieldComponent : MonoBehaviour
{
  public bool absorbAllDamage = true;
  public float maxShield = 1;
  public float shield = 0;


  public Action OnNoShield;
  public Action<GameObject> OnLoseShield;
  public Action OnGainShield;
  public Action<GameObject, float> OnAffectShield;

  public float GetShield()
  {
    return shield;
  }

  public void ResetShield()
  {
    shield = maxShield;
  }

  public void SetShield(float value)
  {
    shield = value;
  }

  public void AffectShield(float value, GameObject source = null)
  {
    if (shield >= 0)
    {
      if (value < 0) OnLoseShield?.Invoke(source);
      if (value > 0) OnGainShield?.Invoke();

      shield += value;
    }

    if (shield > maxShield) shield = maxShield;
    if (shield <= 0)
    {
      shield = 0;
      OnNoShield?.Invoke();
    }

    OnAffectShield?.Invoke(source, shield);
  }
}
