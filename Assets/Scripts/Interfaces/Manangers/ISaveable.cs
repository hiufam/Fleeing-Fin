public interface ISaveable<T>
{
  public void Save(ref T data);

  public void Load(T data);
}