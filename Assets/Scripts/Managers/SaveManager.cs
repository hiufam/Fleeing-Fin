using System.IO;
using UnityEngine;

[System.Serializable]
public struct SaveData
{
  public PlayerSaveData playerSaveData;
  public SkillsSaveData skillsSaveData;
}

public class SaveManager
{
  private static SaveData saveData = new SaveData();

  public static string SaveFileName()
  {
    string saveFile = Application.persistentDataPath + "/saves" + ".save";
    return saveFile;
  }

  public static void Cheat()
  {  
    GameManager.Instance.Balance = 10000;

    saveData.playerSaveData.coins = GameManager.Instance.Balance;

    string jsonData = JsonUtility.ToJson(saveData, true);

    File.WriteAllText(SaveFileName(), jsonData);
    Load();

    Debug.Log("Game Cheated: true");
  }

  public static void Delete()
  {
    string path = SaveFileName();
    if (File.Exists(path))
    {
      File.Delete(path);

      saveData = new SaveData();

      string jsonData = JsonUtility.ToJson(saveData, true);

      File.WriteAllText(SaveFileName(), jsonData);
      Load();

      Debug.Log("Game Data: Deleted");
    }
  }

  public static void Save()
  {
    HandleSaveData();
    string jsonData = JsonUtility.ToJson(saveData, true);

    File.WriteAllText(SaveFileName(), jsonData);
  }

  private static void HandleSaveData()
  {
    GameManager.Instance.player.Save(ref saveData.playerSaveData);
    GameManager.Instance.skillsSet.Save(ref saveData.skillsSaveData);

    string jsonData = JsonUtility.ToJson(saveData, true);

    Debug.Log(string.Format("Game Saved: {0}", jsonData));
  }

  public static void Load()
  {
    string path = SaveFileName();
    
    if (File.Exists(path))
    {
      string saveContent = File.ReadAllText(path);

      saveData = JsonUtility.FromJson<SaveData>(saveContent);
      HandleLoadData();  
    }
  }

  private static void HandleLoadData()
  {
    PlayerSaveData playerSaveData = saveData.playerSaveData;
    SkillsSaveData skillsSaveData = saveData.skillsSaveData;

    GameManager.Instance.player.Load(playerSaveData);
    GameManager.Instance.skillsSet.Load(skillsSaveData);

    Debug.Log(string.Format("Game Loaded: \n Player height: {0} \n Player coins: {1}", 
      playerSaveData.height, playerSaveData.coins
    ));
  }
}

