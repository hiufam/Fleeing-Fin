using System;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

[CreateAssetMenu(fileName = "CustomChunkScriptable", menuName = "Scriptable Objects/CustomChunkScriptable")]
public class CustomChunkScriptable : ScriptableObject
{
  public int width;
  public int height;
  public int[] values;
  public float padding;
  public float spacing;
  public ObjectType[] objectTypes;

  public int2 GetIndices(int index)
  {
    return new int2(index % width, index / width);
  }

  public int Get(int x, int y)
  {
    int value = values[y * width + x];
    return value;  
  }

  public void Set(int x, int y, int value)
  {
    values[y * width + x] = value;
  }

  public void Clear()
  {
    for (int i = 0; i < values.Length; i++)
    {
      Array.Fill(values, -1);
    }
  }

  public void Reset()
  {
    width = 0;
    height = 0;
  }
}
