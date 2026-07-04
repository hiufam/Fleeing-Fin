using UnityEngine;

public class Powerup : ChunkObject
{
  public float duration = 1f;

  public override Chunk Chunk {get; set;}

  public override ObjectType Type => ObjectType.Powerup;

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
}
