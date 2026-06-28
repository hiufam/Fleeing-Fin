using UnityEngine;

public class PlasmaBeam : MonoBehaviour
{
  public Sweeper sweeper;
  public float damage = 1f;

  void OnTriggerEnter2D(Collider2D collision)
  {
    GameObject gameObject = collision.gameObject;
    Hit(gameObject);
  }

  private void Hit(GameObject gameObject)
  {
    if (gameObject.TryGetComponent(out HealthComponent healthComponent) && sweeper != null)
    {
      healthComponent.AffectHealth(-damage, sweeper.gameObject);
    }
  }
}