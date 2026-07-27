using TMPro;
using UnityEngine;

public class HeartsCount : MonoBehaviour
{
  public TextMeshProUGUI textMesh;

  void Start()
  {
    textMesh = GetComponent<TextMeshProUGUI>();
  }
}
