using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Animations;

public class ItemInfoOverlayElement : MonoBehaviour
{
  public bool closeOnClick = true;
  public ItemElement element;
  public Action<ItemElement> onEquip;
  public Action<ItemElement> onOpenInfo;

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

  public void OnEquip()
  {
    onEquip?.Invoke(element);
    if (closeOnClick) gameObject.SetActive(false);
  }

  public void OnOpenInfo()
  {
    onOpenInfo?.Invoke(element);
    if (closeOnClick) gameObject.SetActive(false);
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
