using System;
using UnityEngine;

[Serializable]
public struct ShopItemScriptable
{
  public float price;
  public int quantity;
  public ItemScriptable item;
}

[CreateAssetMenu(fileName = "ShopScriptable", menuName = "Scriptable Objects/ShopScriptable")]
public class ShopScriptable : ScriptableObject
{
  public ShopItemScriptable[] shopItemsScriptable;

  public ShopItemScriptable? GetItemById(int id)
  {
    foreach (var shopItem in shopItemsScriptable)
    {
      if (shopItem.item.id == id)
      {
        return shopItem;
      }
    }

    return null;
  }
}
