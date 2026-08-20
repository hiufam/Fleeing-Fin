using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public struct CleanData
{
  public GameObject go;
  public ICleanable cleanable;
}

// This class is use for cleaning objects before reseting game
public class ObjectsCleaningManager : MonoBehaviour
{
  private List<CleanData> cleanDatas = new();

  private static ObjectsCleaningManager instance;
  
  public static ObjectsCleaningManager Instance
  {
    get
    {
      if (instance == null)
      {
        instance = FindAnyObjectByType<ObjectsCleaningManager>();

        if (instance == null)
        {
          GameObject go = new GameObject(typeof(ObjectsCleaningManager).Name);
          instance = go.AddComponent<ObjectsCleaningManager>();
        }
      }
      return instance;
    }
  }

  public void Register(ICleanable cleable, GameObject go)
  {
    cleanDatas.Add(new CleanData()
    {
      cleanable = cleable,
      go = go,
    });
  }

  public async Task CleanAsync()
  {
    foreach (var cleanData in cleanDatas)
    {
      GameObject go = cleanData.go;

      if (go == null) continue;
      cleanData.cleanable.RemoveSelf();
    }
  }
}
