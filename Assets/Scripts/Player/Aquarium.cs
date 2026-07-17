using System.Linq;
using UnityEngine;

public class Aquarium : MonoBehaviour
{
  public Shockwave shockwave;
  public Sprite damagedSprite;
  public SpriteRenderer backgroundSpriteRenderer;
  public ParticleSystem explostionParticles;
  public ParticleSystem waterParticles;

  private SpriteRenderer spriteRenderer;
  private SimpleAnimator animator;
  private ParticleSystem waterParticlesInstance;
  private Vector3 time2Scale = new Vector3(2, 2, 1);

  void Awake()
  {
    spriteRenderer = GetComponent<SpriteRenderer>();
    animator = GetComponent<SimpleAnimator>();
  }

  public void Explode()
  {
    shockwave.CallShockWave();
    spriteRenderer.sprite = damagedSprite;
    spriteRenderer.color = Color.gray;
    backgroundSpriteRenderer.enabled = false;
    animator.Stop();

    SpawnWaterParticles();
    SpawnExplosionParticles(transform.position, time2Scale);
    SpawnExplosionParticles((Vector2)transform.position + Vector2.left);
    SpawnExplosionParticles((Vector2)transform.position + Vector2.right);
  }  

  private void SpawnExplosionParticles(Vector2 pos, Vector3? scale = null)
  {
    ParticleSystem explosionParticle = Instantiate(explostionParticles, pos, Quaternion.identity);
    if (scale != null)
      explosionParticle.transform.localScale = scale.Value;
  }

  private void SpawnWaterParticles()
  {
    waterParticlesInstance = Instantiate(waterParticles, transform.position, Quaternion.identity);
  }
}
