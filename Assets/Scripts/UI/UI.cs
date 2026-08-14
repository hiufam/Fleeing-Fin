using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class UI : MonoBehaviour
{
  [SerializeField] private Player player;
  static private int UILayer = 5;
  
  // Source: https://discussions.unity.com/t/how-to-detect-if-mouse-is-over-ui/821330
  //Returns 'true' if we touched or hovering on Unity UI element.
  static public bool IsPointerOverUIElement(Vector3 clickPos)
  {
    return IsPointerOverUIElement(GetEventSystemRaycastResults(clickPos));
  }


  //Returns 'true' if we touched or hovering on Unity UI element.
  static private bool IsPointerOverUIElement(List<RaycastResult> eventSystemRaysastResults)
  {
    for (int index = 0; index < eventSystemRaysastResults.Count; index++)
    {
      RaycastResult curRaysastResult = eventSystemRaysastResults[index];
      if (curRaysastResult.gameObject.layer == UILayer)
        return true;
    }
    return false;
  }


  //Gets all event system raycast results of current mouse or touch position.
  static List<RaycastResult> GetEventSystemRaycastResults(Vector3 clickPos)
  {
    PointerEventData eventData = new PointerEventData(EventSystem.current);
    eventData.position = clickPos;

    List<RaycastResult> raysastResults = new List<RaycastResult>();
    EventSystem.current.RaycastAll(eventData, raysastResults);
    return raysastResults;
  }
}
