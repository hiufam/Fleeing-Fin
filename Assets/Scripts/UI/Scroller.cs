using UnityEngine;
using UnityEngine.UI;

public class Scroller : MonoBehaviour
{
  [SerializeField] private RawImage img;
  [SerializeField] private float x, y;

  void Update()
  {
    // img.uvRect = new Rect(img.uvRect.position + new Vector2(x, y) * Time.deltaTime, img.uvRect.size);
  }

  public void ScrollImage(float sx, float sy)
  {
    img.uvRect = new Rect(img.uvRect.position + new Vector2(sx, sy), img.uvRect.size);
  }
}
