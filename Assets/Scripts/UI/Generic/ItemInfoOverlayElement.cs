using System;
using Unity.VisualScripting;
using UnityEngine;

public class ItemInfoOverlayElement : MonoBehaviour
{
  public ItemElement element;
  public Action<ItemElement> onEquip;

  private void Awake()
  {
    UI.OnClick += DetectClickOutside;
  }

  public void OnEquip()
  {
    onEquip?.Invoke(element);
  }

  private void DetectClickOutside(Vector2 pos)
  {
    bool isOverElement = UI.IsPointerOverUIElement(pos, gameObject);
    if (!isOverElement)
    {
      gameObject.SetActive(false);

      if(element) element.OnDeselectEvent();
    }
  }
}
