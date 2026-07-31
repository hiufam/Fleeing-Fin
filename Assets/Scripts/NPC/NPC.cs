public enum NPCType
{
  Penguin
}

public abstract class NPC : ChunkObject
{
  public override ObjectType Type => ObjectType.NPC;

  public override void LoadInitData(object data)
  {
  }

  public virtual void Destruct() {}
}