using System;
using UnityEngine;

public class ShieldComponent : MonoBehaviour
{
  public bool absorbAllDamage = true;
  public float maxShield = 1;
  public float shield = 0;


  public Action OnNoShield;
  public Action<GameObject> OnShieldLose;
  public Action OnShieldGain;
  public Action<GameObject, float> OnShieldChange;

  public float GetShield()
  {
    return shield;
  }

  public void ResetShield()
  {
    shield = maxShield;

    OnShieldChange?.Invoke(null, shield);
  }

  public void SetShield(float value)
  {
    shield = value;

    OnShieldChange?.Invoke(null, shield);
  }

  public void AffectShield(float value, GameObject affectShieldSource = null)
  {
    if (shield >= 0)
    {
      if (value < 0) OnShieldLose?.Invoke(affectShieldSource);
      if (value > 0) OnShieldGain?.Invoke();

      shield += value;
    }

    if (shield > maxShield) shield = maxShield;
    if (shield <= 0)
    {
      shield = 0;
      OnNoShield?.Invoke();
    }

    OnShieldChange?.Invoke(affectShieldSource, shield);
  }
}
