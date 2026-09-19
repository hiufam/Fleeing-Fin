using UnityEngine;

public enum EnemyType
{
  Rocket,
  RocketLaunchPad,
  Seeker,
  Sweeper,
}
public abstract class Enemy : MonoBehaviour, IEnemy
{
  public abstract EnemyType EType { get; } 
}

public interface IEnemy 
{
  public EnemyType EType { get; } 
}
