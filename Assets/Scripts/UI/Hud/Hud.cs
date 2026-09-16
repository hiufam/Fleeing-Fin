using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[Serializable]
public struct StatMap
{
  public string uniqueName;
  public StatContainer container;
}

public class Hud : MonoBehaviour
{
  [SerializeField] public StatMap[] statContainers;
  public float delay = 0.1f; 

  private Coroutine deplayCouroutine;

  public void EnableStats(string[] names = null, bool delayEnabled = true)
  {
    if (names == null) return;
    
    List<Action> actions = null;
    if (delayEnabled) actions = new();

    Array.ForEach(statContainers, (stat) =>
    {
      if (names.Contains(stat.uniqueName))
      {
        if (delayEnabled)
          actions?.Add(stat.container.Enable);  
        else
          stat.container.Enable();
      } 
    });

    if (deplayCouroutine != null) StopCoroutine(deplayCouroutine);
    if (delayEnabled) deplayCouroutine = StartCoroutine(DelayedActions(delay, actions.ToArray()));
  }

  public void DisableStats(string[] names = null, bool delayEnabled = true)
  {
    
    if (names == null) return;
    
    List<Action> actions = null;
    if (delayEnabled) actions = new();

    Array.ForEach(statContainers, (stat) =>
    {
      if (names.Contains(stat.uniqueName))
      {
        if (delayEnabled)
          actions?.Add(stat.container.Disable);  
        else
          stat.container.Disable();
      } 
    });

    if (deplayCouroutine != null) StopCoroutine(deplayCouroutine);
    if (delayEnabled) deplayCouroutine = StartCoroutine(DelayedActions(delay, actions.ToArray()));
  }

  private IEnumerator DelayedActions(float delay = 0.2f, Action[] actions = null)
  {
    if (actions == null) yield break;

    for (int i = 0; i < actions.Length; i++)
    {
      actions[i]?.Invoke();
      yield return new WaitForSeconds(delay);
    }
  }
}
