using System;
using UnityEngine;

public class HealthComponent : MonoBehaviour
{
  [SerializeField] private ShieldComponent shieldComponent;
  public float maxHealth = 3;
  public float health = 3;
  public bool isInvulnerable = false;
  public bool isDead = false;

  public Action OnNoHealth;
  public Action<GameObject> OnLoseHealth;
  public Action OnGainHealth;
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
    if (isInvulnerable && value < 0) return;

    float affectedValue = value;

    if (shieldComponent && shieldComponent.GetShield() > 0 && affectedValue < 0)
    {
      if (shieldComponent.absorbAllDamage)
      {
        shieldComponent.AffectShield(-1);
        return;
      }
      else
      {
        float shield = shieldComponent.GetShield();
        shieldComponent.AffectShield(-affectedValue);

        affectedValue = Mathf.Max(0, affectedValue - shield);
      }
    }

    // Set health
    if (health >= 0)
    {
      if (affectedValue < 0) OnLoseHealth?.Invoke(source);
      if (affectedValue > 0) OnGainHealth?.Invoke();
      
      health += affectedValue;
    }

    // Clam values
    if (health > maxHealth) health = maxHealth;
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
