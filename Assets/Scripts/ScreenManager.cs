using UnityEngine;

public class ScreenManager : MonoBehaviour
{
  public ScreenOrientation screenOrientation = ScreenOrientation.LandscapeLeft;

  void Start()
  {
    Screen.orientation = screenOrientation;
  }
}