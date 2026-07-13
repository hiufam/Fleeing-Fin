using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "CustomChunkScriptable", menuName = "Scriptable Objects/CustomChunkScriptable")]
public class CustomChunkScriptable : ScriptableObject
{
  public int width;
  public int height;
  public int[] values;

  public int Get(int x, int y)
  {
    return values[y * width + x];
  }

  public void Set(int x, int y, int value)
  {
    values[y * width + x] = value;
  }

  public void Clear()
  {
    for (int i = 0; i < values.Length; i++)
    {
      values[i] = 0;
    }
  }

  public void Reset()
  {
    width = 0;
    height = 0;
  }
}
