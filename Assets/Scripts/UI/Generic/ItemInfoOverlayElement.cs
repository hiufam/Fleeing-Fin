using System;
using UnityEngine;
using UnityEngine.Animations;

public class ItemInfoOverlayElement : MonoBehaviour
{
  [Header("Attributes")]
  public bool closeOnClick = true;
  public ItemElement element;

  [Header("UI")]
  public UnityEngine.UI.Button equipButton;
  public UnityEngine.UI.Button removeButton;
  
  public Action<ItemElement> onEquip;
  public Action<ItemElement> onOpenInfo;
  public Action<ItemElement> onRemove;
  public Action<ItemElement> onClose;

  private PositionConstraint positionConstraint;
  

  private void Awake()
  {
    positionConstraint = GetComponent<PositionConstraint>();

    UI.OnClick += DetectClickOutside;
  }

  public void SetPositionConstraint(Transform transform)
  {
    positionConstraint.SetSource(0, new ConstraintSource()
    {
      weight = 1,
      sourceTransform = transform
    });
  }

  public void EnableEquipOption()
  {
    equipButton.gameObject.SetActive(true);
    removeButton.gameObject.SetActive(false);
  }

  public void EnableRemoveOption()
  {
    equipButton.gameObject.SetActive(false);
    removeButton.gameObject.SetActive(true);    
  }

  public void OnEquip()
  {
    if (!element) return;
    element.PlayEquipSound();

    onEquip?.Invoke(element);
    if (closeOnClick) OnClose();
  }

  public void OnRemove()
  {
    if (!element) return;
    element.PlayUnequipSound();

    onRemove?.Invoke(element);
    if (closeOnClick) OnClose();
  }

  public void OnOpenInfo()
  {
    onOpenInfo?.Invoke(element);
    if (closeOnClick) OnClose();
  }

  public void OnClose()
  {
    onClose?.Invoke(element);
    gameObject.SetActive(false);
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
