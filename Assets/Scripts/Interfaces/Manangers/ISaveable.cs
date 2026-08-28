public interface ISaveable<T>
{
  public void Save(ref T data);

  /// <summary>
  /// First called in Game Manager Start method
  /// </summary>  
  public void Load(T data);
}