using TMPro;
using UnityEngine;

public class CoinsCount : MonoBehaviour
{
  private TextMeshProUGUI textMesh;
  private GameManager gameManager;

  void Start()
  {
    gameManager = GameManager.Instance;
    textMesh = GetComponent<TextMeshProUGUI>();
  }

  // Update is called once per frame
  void Update()
  {
    textMesh.text = gameManager.GetCoinCount().ToString();
  }
}
