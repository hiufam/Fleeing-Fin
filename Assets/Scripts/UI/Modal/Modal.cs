using UnityEngine;

public class Modal : MonoBehaviour
{
  public bool closeOnClickOutside;
  public GameObject background;

  private void Awake()
  {

    Close();
  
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
    gameObject.SetActive(true);
    background.SetActive(true);
  } 

  public void Close()
  {
    gameObject.SetActive(false);
    background.SetActive(false);    
  } 

  private void DetectClickOutside(Vector2 pos)
  {
    bool isOverElement = UI.IsPointerOverUIElement(pos, gameObject);
    if (!isOverElement) Close();
  }
}
