using UnityEngine;

public class Spike : ChunkObject
{
  public float damage = 1f;
  public Sprite disabledSprite;

  private SimpleAnimator simpleAnimator;
  private SpriteRenderer spriteRenderer;

  public override ObjectType Type => ObjectType.Spike;

  void OnTriggerEnter2D(Collider2D collision)
  {
    if (!chunkObjectActive) return;

    GameObject gameObject = collision.gameObject;
    Hit(gameObject);
  }

  void Awake()
  {
    spriteRenderer = GetComponent<SpriteRenderer>();
    simpleAnimator = GetComponent<SimpleAnimator>();
  }

  void OnEnable()
  {
    EnableChunkObject();
  }

  public override void DisableChunkObject()
  {
    base.DisableChunkObject();

    simpleAnimator.Stop();
    spriteRenderer.sprite = disabledSprite;
  }

  public override void EnableChunkObject()
  {
    base.EnableChunkObject();

    simpleAnimator.Play();
  }

  public override object GetData()
  {
    return new () {};
  }
  public override void LoadData(object data)
  {
  }

  public override void LoadInitData(object data)
  {
  }

  private void Hit(GameObject gameObject)
  {
    if (gameObject.TryGetComponent(out HealthComponent healthComponent))
    {
      healthComponent.AffectHealth(-damage, this.gameObject);
    }
  }
}
