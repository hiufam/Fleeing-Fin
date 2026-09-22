using System;
using System.Collections;
using System.Linq;
using UnityEngine;

// Source: https://www.youtube.com/watch?v=rq6yGh-piIU
public class TimerFlash : MonoBehaviour
{
  [ColorUsage(true, true)]
  [SerializeField] private Color flashColor = Color.white;
  [SerializeField] private float flashTime = 0.25f;
  [SerializeField] private AnimationCurve flashSpeedCurve;

  private Coroutine timerFlashCoroutine;
  private SpriteRenderer[] spriteRenderers;
  private Material[] materials;

  void Awake()
  {
    spriteRenderers = GetComponentsInChildren<SpriteRenderer>();
    if (TryGetComponent(out SpriteRenderer parentSpriteRenderer))
    {
      spriteRenderers.Append(parentSpriteRenderer);
    }

    Init();
  }

  /// <summary>
  /// -1 loopCount for infinite loop
  /// </summary>
  /// <param name="flashTimeLoopModifier"></param>
  /// <param name="isLoop"></param>
  /// <param name="loopCount"></param>
  public void CallTimerFlash(
    float flashTimeLoopModifier = 0f,
    float minFlashTime = 0f, 
    float maxFlashTime = 0f,
    bool isLoop = false,
    int loopCount = 0,
    Action onFlashFinished = null
  )
  {
    timerFlashCoroutine = StartCoroutine(TimerFlasher(
      flashTimeLoopModifier, 
      minFlashTime, 
      maxFlashTime, 
      isLoop, 
      loopCount,
      onFlashFinished
    ));
  }

  public void StopTimerFlash()
  {
    if (timerFlashCoroutine != null)
      StopCoroutine(timerFlashCoroutine);
    
    SetFlashAmount(0);
  }

  public void ResetFlash()
  {
    SetFlashAmount(0);
  }

  private void Init()
  {
    materials = new Material[spriteRenderers.Length];

    for (int i = 0; i < spriteRenderers.Length; i++)
    {
      Material material = spriteRenderers[i].material;
      materials[i] = material;
    }
  }

  private IEnumerator TimerFlasher(
    float flashTimeLoopModifier = 0f,
    float minFlashTime = 0f, 
    float maxFlashTime = 0f,
    bool isLoop = false,
    int loopCount = 0,
    Action onFlashFinished = null)
  {
    // Set color
    SetFlashColor();

    int loopCounter = 0;

    // Lerp flash amount
    float currentFlashAmount = 0f;
    float elapsedTime = 0f;
    float newFlashTime = Mathf.Max(maxFlashTime, flashTime);

    while (elapsedTime < newFlashTime)
    {
      // iterate elapsedTime
      elapsedTime += Time.deltaTime;

      // lerp flash amount
      currentFlashAmount = Mathf.Lerp(1f, flashSpeedCurve.Evaluate(elapsedTime), elapsedTime / newFlashTime);
      SetFlashAmount(currentFlashAmount);

      if (isLoop && elapsedTime >= newFlashTime && (loopCounter < loopCount || loopCount == -1))
      {
        // Set color
        SetFlashColor();

        elapsedTime = 0f;
        newFlashTime = Mathf.Max(minFlashTime, newFlashTime + flashTimeLoopModifier);

        if (loopCounter < loopCount)
        {
          loopCounter++;
        }
        
        onFlashFinished?.Invoke();
      }

      yield return null;
    }

    SetFlashAmount(0);
  }

  private void SetFlashColor()
  {
    if (materials == null) return;

    for (int i = 0; i < materials.Length; i++)
    {
      Material material = materials[i];
      
      if (material != null)
        materials[i].SetColor("_FlashColor", flashColor);
    }
  }

  private void SetFlashAmount(float amount)
  {
    if (materials == null) return;

    for (int i = 0; i < materials.Length; i++)
    {
      Material material = materials[i];
      
      if (material != null)
        materials[i].SetFloat("_FlashAmount", amount);
    }
  }
}
