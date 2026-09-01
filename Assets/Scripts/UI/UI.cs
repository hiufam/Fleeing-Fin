using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class UI : MonoBehaviour, IPointerClickHandler
{
  [SerializeField] private Player player;
  static private int UILayer = 5;
  static public Action<Vector2> OnClick;

  // Source: https://discussions.unity.com/t/how-to-detect-if-mouse-is-over-ui/821330
  //Returns 'true' if we touched or hovering on Unity UI element.
  static public bool IsPointerOverUIElement(Vector3 clickPos, GameObject element = null)
  {
    return IsPointerOverUIElement(GetEventSystemRaycastResults(clickPos), element);
  }

  // If element is null, regard any elements
  //Returns 'true' if we touched or hovering on Unity UI element.
  static private bool IsPointerOverUIElement(List<RaycastResult> eventSystemRaysastResults, GameObject element = null)
  {
    for (int index = 0; index < eventSystemRaysastResults.Count; index++)
    {
      RaycastResult curRaysastResult = eventSystemRaysastResults[index];

      if (element != null)
      {
        if (curRaysastResult.gameObject.GetEntityId() == element.GetEntityId())
          return true;
      }
      else
      {
        if (curRaysastResult.gameObject.layer == UILayer)
          return true;  
      }      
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

  // Trigger for any elements within UI Canvas
  public void OnPointerClick(PointerEventData eventData)
  {
    Vector2 clickPos = eventData.position;
    OnClick?.Invoke(clickPos);
  }
}
