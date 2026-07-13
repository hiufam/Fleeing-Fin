using UnityEngine;

public class CustomChunk : MonoBehaviour
{
  public CustomChunkScriptable customChunkScriptable;

  void Start()
  {
    Debug.Log(customChunkScriptable.values.Length);
  }
}
