using UnityEngine;

public enum ItemType
{
  Skill,
  Hat,
  Skin,
  Trail,
}

[CreateAssetMenu(fileName = "ItemScriptable", menuName = "Scriptable Objects/ItemScriptable")]
public class ItemScriptable : ScriptableObject
{
  public int id;
  public ItemType type;
  public Sprite icon;
  public GameObject prefab;
  public string description;
  public string title;
}
