using System.IO;
using UnityEngine;

[System.Serializable]
public struct SaveData
{
  public PlayerSaveData playerSaveData;
  public SkillsSaveData skillsSaveData;
  public ShopSaveData shopSaveData;
  public InventorySaveData inventorySaveData;
}

public class SaveManager
{
  private static SaveData saveData = new SaveData();

  public static string GetSavePath(string fileName = "save")
  {
    return Path.Combine(Application.persistentDataPath, fileName);
  }

  public static void Cheat()
  {
    GameManager.Instance.Balance = 10000;

    saveData.playerSaveData.coins = GameManager.Instance.Balance;

    string jsonData = JsonUtility.ToJson(saveData, true);

    File.WriteAllText(GetSavePath(), jsonData);
    Load();

    Debug.Log("Game Cheated: true");
  }

  public static void Delete()
  {
    string path = GetSavePath();
    if (File.Exists(path))
    {
      File.Delete(path);

      saveData = new SaveData();

      string jsonData = JsonUtility.ToJson(saveData, true);

      File.WriteAllText(GetSavePath(), jsonData);
      Load();

      Debug.Log("Game Data: Deleted");
    }
  }

  public static void Save()
  {
    HandleSaveData();

    string path = GetSavePath();
    string jsonData = JsonUtility.ToJson(saveData, true);
    string encryptedData = EncryptionUtility.EncryptString(jsonData);

    try
    {
      File.WriteAllText(path, encryptedData);

      Debug.Log($"File.Exists after WriteAllText: {File.Exists(path)}");

      if (File.Exists(path))
      {
        Debug.Log($"File contents: {File.ReadAllText(path)}");
      }
    }
    catch (System.Exception e)
    {
      Debug.LogError($"Save failed: {e}");
    }

    Debug.Log(string.Format("Game Saved: {0}", jsonData));
  }

  private static void HandleSaveData()
  {
    GameManager.Instance.player.Save(ref saveData.playerSaveData);
    GameManager.Instance.skillsSet.Save(ref saveData.skillsSaveData);
    GameManager.Instance.shop.Save(ref saveData.shopSaveData);
    GameManager.Instance.profle.Save(ref saveData.inventorySaveData);
  }

  // First called at GameManager Start
  public static void Load()
  {
    string path = GetSavePath();

    if (File.Exists(path))
    {
      string saveContent = File.ReadAllText(path);
      string decryptedContent = EncryptionUtility.DecryptString(saveContent);

      saveData = JsonUtility.FromJson<SaveData>(decryptedContent);
      HandleLoadData();

      Debug.Log(string.Format("Game Loaded: {0}", decryptedContent));
    }
  }

  private static void HandleLoadData()
  {
    GameManager.Instance.player.Load(saveData.playerSaveData);
    GameManager.Instance.skillsSet.Load(saveData.skillsSaveData);
    GameManager.Instance.shop.Load(saveData.shopSaveData);
    GameManager.Instance.profle.Load(saveData.inventorySaveData);
  }
}

