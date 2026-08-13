using TMPro;
using UnityEngine;

public class HeightCount : MonoBehaviour
{
  public int leftPadding = 8;
  public int width = 10;

  public TextMeshProUGUI textMesh;

  private GameManager gameManager;
  private RectTransform rectTransform;

  void Start()
  {
    gameManager = GameManager.Instance;
    rectTransform = GetComponent<RectTransform>();
  }

  void Update()
  {
    int heightCount = (int)gameManager.GetHeightCount();
    string countText = heightCount.ToString(); 
    
    textMesh.text = countText + "m";
    rectTransform.sizeDelta = new Vector2((countText.Length + 1) * width + leftPadding, rectTransform.sizeDelta.y);
  }
}
