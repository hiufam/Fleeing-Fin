using UnityEngine;

public class Spike : ChunkObject
{
  public float damage = 1f;
  public override ObjectType Type => ObjectType.Spike;
  public override Chunk Chunk {get; set;}

  void OnTriggerEnter2D(Collider2D collision)
  {
    GameObject gameObject = collision.gameObject;
    Hit(gameObject);
  }

  public override object GetData()
  {
    return new () {};
  }
  public override void LoadData(object data)
  {
  }

  public override void LoadInitScriptableData(object data)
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
