using UnityEngine;

public class Spike : ChunkObject
{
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
    // Debug.Log("Death");  
  }

  public override object GetData()
  {
    return new () {};
  }
  public override void LoadData(object data)
  {
    
  }
}
