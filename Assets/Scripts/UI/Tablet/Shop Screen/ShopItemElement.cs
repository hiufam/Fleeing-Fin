using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class ShopItemElement : MonoBehaviour, IPointerDownHandler, IPointerEnterHandler, IPointerExitHandler
{
  [Header("Attributes")]
  public bool isSelected = false;
  public ShopItem shopItem;
  
  [Header("UI")]
  public GameObject soldOutOverlay;

  public Action<ShopItemElement> onItemHighlighted;
  public Action<ShopItemElement> onItemUnhighlighed;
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

  public void SetQuantityAvailablity(bool has)
  {
    if (has)
    {
      soldOutOverlay.SetActive(true);
      soldOutOverlay.transform.SetAsLastSibling();
    }
    else
    {
      soldOutOverlay.SetActive(false);
    }
  }

  public void OnPointerEnterEvent()
  {
    frame.color = Color.yellow;
    onItemHighlighted?.Invoke(this);
  }

  public void OnPointerExitEvent()
  {
    if (isSelected) return;
    frame.color = Color.white;    
    onItemUnhighlighed?.Invoke(this);
  }

  public void OnSelectEvent()
  {
    Select();
    onItemSelected?.Invoke(this);
  }

  public void Select()
  {
    frame.color = Color.yellow;
    isSelected = true;
  }

  public void OnDeselectEvent ()
  {
    frame.color = Color.white;
    isSelected = false;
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