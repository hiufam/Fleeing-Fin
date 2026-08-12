using UnityEngine;

[CreateAssetMenu(fileName = "GlobalItemsScriptable", menuName = "Scriptable Objects/GlobalItemsScriptable")]
public class GlobalItemsScriptable : ScriptableObject
{
  public ItemScriptable[] globalItems;
}
