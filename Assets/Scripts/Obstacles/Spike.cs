using UnityEngine;

public class Spike : ChunkObject
{
  public float damage = 1f;
  public override ObjectType Type => ObjectType.Spike;
  public override Chunk Chunk {get; set;}

  // Start is called once before the first execution of Update after the MonoBehaviour is created
  void Start()
  {

  }

  // Update is called once per frame
  void Update()
  {

  }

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

  private void Hit(GameObject gameObject)
  {
    if (gameObject.TryGetComponent(out HealthComponent healthComponent))
    {
      healthComponent.AffectHealth(-damage, this.gameObject);
    }
  }
}
