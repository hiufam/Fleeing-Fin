using System;
using UnityEngine;

public class SeekerElectricWave : MonoBehaviour
{
  public Seeker seeker;
  private SimpleAnimator electricWaveAnimator;
  private CircleCollider2D cl;

  void Start()
  {
    electricWaveAnimator = GetComponent<SimpleAnimator>();
    cl = GetComponent<CircleCollider2D>();

    DeativateAttack();
  }

  public void ActivateAttack(Action onAttackEnd)
  {
    cl.enabled = true;

    electricWaveAnimator.Play();
    electricWaveAnimator.onFramePlayed = () =>
    {
      cl.radius += 0.25f;      
    };
    electricWaveAnimator.onEnd = () =>
    {
      DeativateAttack();
      onAttackEnd?.Invoke();
    };
  }

  public void DeativateAttack()
  {
    cl.radius = 1f;
    cl.enabled = false;
  }

  void OnTriggerEnter2D(Collider2D collision)
  {
    Hit(collision.gameObject);
  }

  private void Hit(GameObject gameObject)
  {
    if (gameObject.TryGetComponent(out HealthComponent healthComponent))
    {
      healthComponent.AffectHealth(-seeker.damage, seeker.gameObject);
    }
  }
}
