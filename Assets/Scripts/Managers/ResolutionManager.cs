using System.Collections.Generic;
using TMPro;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering.Universal;

// Source: https://www.youtube.com/watch?v=HnvPNoU9Wjw
public class ResolutionManager : MonoBehaviour
{
  [SerializeField] private TMP_Dropdown resolutionDropdown;
  [SerializeField] private GameObject graphicSection;
  // [SerializeField] int intentedPPU = 24;
  // [SerializeField] int2 intentedResolution = new int2(1280, 720);
  [SerializeField] PixelPerfectCamera pixelPerfectCamera;

  private Resolution[] resolutions;
  private List<Resolution> filteredResolutions;

  private float currentRefreshRate;
  private int currentResolutionIndex = 0;
  private Vector2 lastScreenSize;

  // Source: https://discussions.unity.com/t/when-the-resolution-is-changed-what-method-will-be-called/121541/3
  public delegate void ScreenSizeChangeEventHandler(int Width, int Height);
  public event ScreenSizeChangeEventHandler ScreenSizeChangeEvent;

  protected virtual void OnScreenSizeChange(int Width, int Height)
  {
    if (ScreenSizeChangeEvent != null) 
      ScreenSizeChangeEvent(Width, Height);
  
    // if (pixelPerfectCamera != null)
    // {
    //   int newPPU = Width / intentedResolution.x * intentedPPU;
    //   pixelPerfectCamera.assetsPPU = newPPU;
    // }
  }

  // private void Update()
  // {
  //   Vector2 screenSize = new Vector2(Screen.width, Screen.height);

  //   if (lastScreenSize != screenSize)
  //   {
  //     lastScreenSize = screenSize;
  //     OnScreenSizeChange(Screen.width, Screen.height);
  //   }
  // }

  private void Start()
  {
    if (Application.platform == RuntimePlatform.WebGLPlayer || Application.isMobilePlatform)
    {
      graphicSection.SetActive(false);
      return;
    }

    // Screen.SetResolution(intentedResolution.x, intentedResolution.y, true);
    lastScreenSize = new Vector2(Screen.width, Screen.height);

    resolutions = Screen.resolutions;
    filteredResolutions = new List<Resolution>();

    resolutionDropdown.ClearOptions();
    currentRefreshRate = (float)Screen.currentResolution.refreshRateRatio.value;

    for (int i = 0; i < resolutions.Length; i++)
    {
      if ((float)resolutions[i].refreshRateRatio.value == currentRefreshRate)
      {
        filteredResolutions.Add(resolutions[i]);
      }
    }

    List<string> options = new List<string>();

    for (int i = 0; i < filteredResolutions.Count; i++)
    {
      string resolutionOption = filteredResolutions[i].width + "x" + filteredResolutions[i].height;
      options.Add(resolutionOption);

      if (filteredResolutions[i].width == Screen.width && filteredResolutions[i].height == Screen.height)
      {
        currentResolutionIndex = i;
      }
    }

    resolutionDropdown.AddOptions(options);
    resolutionDropdown.value = currentResolutionIndex;
    resolutionDropdown.RefreshShownValue();
  }

  public void SetResolution(int index)
  {
    Resolution resolution = filteredResolutions[index];
    Screen.SetResolution(resolution.width, resolution.height, true);
  }
}
