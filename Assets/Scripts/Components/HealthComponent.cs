using System;
using UnityEngine;

public class HealthComponent : MonoBehaviour
{
  public float maxHealth = 3;
  private float health = 3;
  public bool isInvulnerable = false;
  public bool isDead = false;

  public Action OnNoHealth;
  public Action<GameObject> OnLoseHealth;
  public Action<GameObject, float> OnAffectHealth;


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
    isDead = false;
    health = maxHealth;
  }

  public void SetHealth(float value, bool revive = false)
  {
    if (revive) 
      isDead = false;

    health = value;
  }

  public void AffectHealth(float value, GameObject source = null)
  {
    if (health >= 0)
    {
      if (value < 0)
      {
        if (isInvulnerable) return;
        OnLoseHealth?.Invoke(source);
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

      if (!isDead)
      {
        isDead = true;
        OnNoHealth?.Invoke();
      }
    }

    OnAffectHealth?.Invoke(source, health);
  }
}
