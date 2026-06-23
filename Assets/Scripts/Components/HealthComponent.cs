using UnityEngine;

public class HealthComponent : MonoBehaviour
{
  public int maxHealth = 3;
  private int health = 3;

  public int GetHealth()
  {
    return health;
  }

  public void SetHealth(int value)
  {
    if (health > 0)
    {
      health += value;
    }

    if (health > maxHealth)
    {
      health = maxHealth;
    }

    if (health < 0)
    {
      health = 0;
    }
  }
}
