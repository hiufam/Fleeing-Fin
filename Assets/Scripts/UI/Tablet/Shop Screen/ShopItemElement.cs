using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class ShopItemElement : MonoBehaviour
{
  public bool isSelected = false;
  public ShopItem shopItem;
  
  public Action<ShopItemElement> onItemHighlighted;
  public Action<ShopItemElement> onItemSelected;

  private Image frame;

  private void Awake()
  {
    frame = GetComponent<Image>();
  }

  public void Init(ShopItem shopItem)
  {
    this.shopItem = shopItem;
  }

  public void OnPointerEnter()
  {
    frame.color = Color.yellow;
    onItemHighlighted?.Invoke(this);
  }

  public void OnPointerExit()
  {
    if (isSelected) return;
    frame.color = Color.white;    
  }

  public void OnSelect()
  {
    Select();
    onItemSelected?.Invoke(this);
  }

  public void Select()
  {
    frame.color = Color.yellow;
    isSelected = true;
  }

  public void Deselect()
  {
    frame.color = Color.white;
    isSelected = false;
  }
}