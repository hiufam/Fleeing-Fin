using TMPro;
using UnityEngine;

public class AmmoCount : MonoBehaviour
{
  public Shotgun shotgun;

  private TextMeshProUGUI textMesh;

  void Start()
  {
    textMesh = GetComponent<TextMeshProUGUI>();
  }

  void Update()
  {
    int ammoCount = shotgun.GetSecondaryAmmoCount();
    
    if (ammoCount >= 0)
    {
      textMesh.text = $"X {ammoCount}";
    }
  }
}
