using System.Collections.Generic;
using TMPro;
using UnityEngine;


public class ControlsManager : MonoBehaviour
{
  public enum ControlType
  {
    MovementPad,
    Touch,    
  }
  [HideInInspector] public ControlType controlType;
  

  [SerializeField] private TMP_Dropdown controlsDropdown;
  [SerializeField] private GameObject controlsSection;

  public static ControlsManager Instance;

  private void Awake()
  {
    Instance = this;
  }

  private void Start()
  {
    InitSetting();
    ToggleVisibility();
    AddOptions();
  }

  private void AddOptions()
  {
    controlsDropdown.ClearOptions();
    List<string> options = new List<string>() {"Movement Pad", "Touch",};
    controlsDropdown.AddOptions(options);
  }

  public void SetControl(int index)
  {
    PlayerPrefs.SetFloat("controlType", index);
    controlType = (ControlType)index;  
  }

  private void InitSetting()
  {
    int value = GetOrDefaultInt("controlType", 1);
    controlType = (ControlType)value;
    controlsDropdown.value = value;
  }

  private void ToggleVisibility()
  {
    controlsSection.SetActive(Application.isMobilePlatform);
  }

  private int GetOrDefaultInt(string key, int defaultValue)
  {
    if (PlayerPrefs.HasKey(key))
    {
      int value = PlayerPrefs.GetInt(key);
      return value;
    }
    
    return defaultValue;
  }
}
