using System;
using UnityEditor;
using UnityEngine;

// Source: https://www.youtube.com/watch?v=7QjsE9N2kjI
[CustomEditor(typeof(CustomChunkScriptable))]
public class CustomChunkInspector : Editor
{
  private int cellWidth = 40;
  private int cellHeight = 40;
  private int length;
  private Vector2 scrollPos;
  private CustomChunkScriptable matrix;
  private SerializedProperty objectTypes;


  void OnEnable()
  {
    objectTypes = serializedObject.FindProperty("objectTypes");
  }

  public override void OnInspectorGUI()
  {
    // https://docs.unity3d.com/ScriptReference/SerializedObject.Update.html
    serializedObject.Update();

    matrix = (CustomChunkScriptable)target;
    length = matrix.objectTypes.Length;

    EditorGUILayout.PropertyField(objectTypes, true);

    matrix.padding = EditorGUILayout.FloatField("Padding", matrix.padding);
    matrix.spacing = EditorGUILayout.FloatField("Spacing", matrix.spacing);

    matrix.width = EditorGUILayout.IntField("Width", matrix.width);
    matrix.height = EditorGUILayout.IntField("Height", matrix.height);

    int size = matrix.width * matrix.height;

    if (matrix.values == null || matrix.values.Length != size)
      System.Array.Resize(ref matrix.values, size);

    EditorGUILayout.Space();
    
    EditorGUILayout.BeginHorizontal();
    DrawClearButton();
    DrawResetButton();
    EditorGUILayout.EndHorizontal();

    DrawGrid();

    serializedObject.ApplyModifiedProperties();
  }

  private void DrawGrid()
  {
    try
    {
      scrollPos = EditorGUILayout.BeginScrollView(scrollPos);

      for (int i = 0; i < matrix.height; i++)
      {
        EditorGUILayout.BeginHorizontal();

        for (int j = 0; j < matrix.width; j++)
        {
          int? value = matrix.Get(j, i);
          
          ObjectType? element = value == -1 ? null : matrix.objectTypes[(int)value % length];

          if (GUILayout.Button(
            element != null ? element.ToString() : "",  
            GUILayout.Width(cellWidth), 
            GUILayout.Height(cellHeight)
          ))
          {
            if (value != -1)
            {
              int nextValue = (int)value + 1 >= length ? -1 : NextIndex((int)value);
              matrix.Set(j, i, nextValue);
            } 
            else
            {
              int nextValue = NextIndex(-1);
              matrix.Set(j, i, nextValue);
            }

            EditorUtility.SetDirty(matrix);
          }
        }

        EditorGUILayout.EndHorizontal();
      }
      EditorGUILayout.EndScrollView();

    }
    catch (System.Exception e)
    {
      Debug.LogWarning(e);
    }
  }

  private void DrawResetButton()
  {
    if (GUILayout.Button("Reset"))
    { 
      matrix.Reset();
    }
  }

  private void DrawClearButton()
  {
    if (GUILayout.Button("Clear"))
    {
      matrix.Clear();
    }
  }

  private int NextIndex(int index)
  {
    int result = ++index % length;
    return result;
  }
}
