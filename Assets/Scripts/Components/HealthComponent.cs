using System;
using UnityEngine;

public class HealthComponent : MonoBehaviour
{
  [SerializeField] private ShieldComponent shieldComponent;
  public float maxHealth = 3;
  public float health = 3;
  public bool isInvulnerable = false;
  public bool isDead = false;
  public bool affectSelfOnly = false;

  public Action OnNoHealth;
  public Action<GameObject> OnHealthLose;
  public Action OnHealthGain;
  public Action<GameObject, float> OnHealthChange;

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

    OnHealthChange?.Invoke(null, health);
  }

  public void SetHealth(float value, bool revive = false)
  {
    if (revive) 
      isDead = false;

    health = value;

    OnHealthChange?.Invoke(null, health);
  }

  public void AffectHealth(float value, GameObject affectHealthSource = null, bool ignoreInvulnerbility = false, bool ignoreShield = false)
  {
    if (affectSelfOnly && affectHealthSource && affectHealthSource != gameObject) return;
    if (!ignoreInvulnerbility && isInvulnerable && value < 0) return;

    float affectedValue = value;

    if (!ignoreShield && shieldComponent && shieldComponent.GetShield() > 0 && affectedValue < 0)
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
      if (affectedValue < 0) OnHealthLose?.Invoke(affectHealthSource);
      if (affectedValue > 0) OnHealthGain?.Invoke();
      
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

    OnHealthChange?.Invoke(affectHealthSource, health);
  }
}
