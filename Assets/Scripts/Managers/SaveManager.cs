using System.IO;
using UnityEngine;

[System.Serializable]
public struct SaveData
{
  public PlayerSaveData playerSaveData;
}

public class SaveManager
{
  private static SaveData saveData = new SaveData();

  public static string SaveFileName()
  {
    string saveFile = Application.persistentDataPath + "/saves" + ".save";
    return saveFile;
  }

  public static void Save()
  {
    HandleSaveData();

    File.WriteAllText(SaveFileName(), JsonUtility.ToJson(saveData, true));
  }

  private static void HandleSaveData()
  {
    GameManager.Instance.player.Save(ref saveData.playerSaveData);
  }

  public static void Load()
  {
    string saveContent = File.ReadAllText(SaveFileName());

    saveData = JsonUtility.FromJson<SaveData>(saveContent);
    HandleLoadData(); 
  }

  private static void HandleLoadData()
  {
    GameManager.Instance.player.Load(saveData.playerSaveData);
  }
}

