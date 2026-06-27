using TMPro;
using UnityEngine;

public class UsageCount : MonoBehaviour
{
  public Weapon weapon;

  private TextMeshProUGUI textMesh;

  void Start()
  {
    textMesh = GetComponent<TextMeshProUGUI>();
  }

  void Update()
  {
    int usageCount = weapon.GetUsageCount();
    
    if (usageCount >= 0)
    {
      textMesh.text = $"X {usageCount}";
    }
  }
}
