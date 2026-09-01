using UnityEngine;

public class ItemInfoOverlayElement : MonoBehaviour
{
  public ItemElement element;

  private void Awake()
  {
    UI.OnClick += DetectClickOutside;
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
