using TMPro;
using UnityEngine;

public class HeartsCount : MonoBehaviour
{
  public HealthComponent healthComponent;

  private TextMeshProUGUI textMesh;

  void Start()
  {
    textMesh = GetComponent<TextMeshProUGUI>();
  }

  // Update is called once per frame
  void Update()
  {
    float health = healthComponent.GetHealth();
    
    if (health >= 0)
    {
      textMesh.text = $"X {health}";
    }
  }
}
