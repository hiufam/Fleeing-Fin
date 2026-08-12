using UnityEngine;

[CreateAssetMenu(fileName = "ShopScriptable", menuName = "Scriptable Objects/ShopScriptable")]
public class ShopScriptable : ScriptableObject
{
  public ShopItem[] shopItems;

  public ShopItem? GetItemById(int id)
  {
    foreach (var shopItem in shopItems)
    {
      if (shopItem.item.id == id)
      {
        return shopItem;
      }
    }

    return null;
  }
}
