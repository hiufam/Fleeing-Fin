using UnityEngine;

public class Modal : MonoBehaviour
{
  public bool closeOnClickOutside;
  public GameObject background;

  private void Awake()
  {
    if (closeOnClickOutside)
    {
      UI.OnClick += DetectClickOutside;
    }
  }

  private void Start()
  {
    ModalContext.Register(this);
  }

  public virtual void Open()
  {
    background.SetActive(true);
    gameObject.SetActive(true);
  } 

  public void Close()
  {
    background.SetActive(false);    
    gameObject.SetActive(false);
  } 

  private void DetectClickOutside(Vector2 pos)
  {
    bool isOverElement = UI.IsPointerOverUIElement(pos, gameObject);
    if (!isOverElement) Close();
  }
}
