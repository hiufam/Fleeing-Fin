using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ItemSlotElement : MonoBehaviour, IPointerDownHandler, IPointerEnterHandler, IPointerExitHandler
{
  [Header("Attributes")]
  public bool isSelected = false;
  public Item item = null;
  
  [Header("UI")]
  public Image itemImageDisplay;

  public Action<ItemSlotElement> onHighlighted;
  public Action<ItemSlotElement> onUnhighlighed;
  public Action<ItemSlotElement> onSelected;


  public void AddItem(Item item)
  {
    this.item = item;

    itemImageDisplay.enabled = true;
    itemImageDisplay.sprite = item.attributes.icon;
    itemImageDisplay.SetNativeSize();
  }

  public void RemoveItem()
  {
    item = null;

    itemImageDisplay.enabled = false;
  }

  public void OnPointerEnterEvent()
  {
    onHighlighted?.Invoke(this);
  }

  public void OnPointerExitEvent()
  {
    onUnhighlighed?.Invoke(this);
  }

  public void OnSelectEvent()
  {
    onSelected?.Invoke(this);
  }

  // Using interface so event can be bubbled
  public void OnPointerDown(PointerEventData eventData)
  {
    OnSelectEvent();
  }

  public void OnPointerEnter(PointerEventData eventData)
  {
    OnPointerEnterEvent();
  }

  public void OnPointerExit(PointerEventData eventData)
  {
    OnPointerExitEvent();
  }
}