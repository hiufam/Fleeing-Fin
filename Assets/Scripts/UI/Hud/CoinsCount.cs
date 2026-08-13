using TMPro;
using UnityEngine;

public class CoinsCount : MonoBehaviour
{
  public int leftPadding = 8;
  public int width = 10;

  public TextMeshProUGUI textMesh;

  private RectTransform rectTransform;

  private GameManager gameManager;

  void Start()
  {
    gameManager = GameManager.Instance;
    rectTransform = GetComponent<RectTransform>();
  }

  // Update is called once per frame
  void Update()
  {
    int coinCounts = gameManager.GetCoinCount();
    string countText = coinCounts.ToString(); 
    
    textMesh.text = countText;

    rectTransform.sizeDelta = new Vector2(countText.Length * width + leftPadding, rectTransform.sizeDelta.y);
  }
}
