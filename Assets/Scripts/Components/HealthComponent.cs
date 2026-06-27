using System;
using UnityEngine;

public class HealthComponent : MonoBehaviour
{
  public float maxHealth = 3;
  private float health = 3;

  public Action OnNoHealth;
  public Action OnLoseHealth;

  void Start()
  {
    health = maxHealth;
  }

  public float GetHealth()
  {
    return health;
  }

  public void ResetHealth()
  {
    health = maxHealth;
  }

  public void AffectHealth(float value)
  {
    if (health >= 0)
    {
      if (value < 0)
      {
        OnLoseHealth?.Invoke();
      }
      health += value;
    }

    if (health > maxHealth)
    {
      health = maxHealth;
    }

    if (health <= 0)
    {
      health = 0;
      OnNoHealth?.Invoke();
    }
  }
}
