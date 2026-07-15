public enum NPCType
{
  Penguin
}

public abstract class NPC : ChunkObject
{
  public override ObjectType Type => ObjectType.NPC;

  public override object GetData()
  {
    throw new System.NotImplementedException();
  }

  public override void LoadData(object data)
  {
    throw new System.NotImplementedException();
  }

  public override void LoadInitScriptableData(object data)
  {
    throw new System.NotImplementedException();
  }
}