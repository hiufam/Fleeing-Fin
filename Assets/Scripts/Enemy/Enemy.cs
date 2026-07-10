using UnityEngine;

public enum EnemyType
{
  Rocket,
  RocketLaunchPad,
}
public abstract class Enemy : MonoBehaviour
{
  public abstract EnemyType Type { get; } 
}
