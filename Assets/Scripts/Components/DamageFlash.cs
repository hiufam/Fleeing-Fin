using System.Collections;
using System.Linq;
using UnityEngine;

// Source: https://www.youtube.com/watch?v=rq6yGh-piIU
public class DamageFlash : MonoBehaviour
{
  [ColorUsage(true, true)]
  [SerializeField] private Color flashColor = Color.white;
  [SerializeField] private float flashTime = 0.25f;
  [SerializeField] private AnimationCurve flashSpeedCurve;
  [SerializeField] private bool isLoop = false;
  [SerializeField] private int loopCount = 8;

  private Coroutine damangeFlashCoroutine;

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

  public void CallDamageFlash()
  {
    damangeFlashCoroutine = StartCoroutine(DamageFlasher());
  }

  private void Init()
  {
    materials = new Material[spriteRenderers.Length];

    for (int i = 0; i < spriteRenderers.Length; i++)
    {
      materials[i] = spriteRenderers[i].material;
    }
  }

  private IEnumerator DamageFlasher()
  {
    // Set color
    SetFlashColor();

    // Lerp flash amount
    float currentFlashAmount = 0f;
    float elapsedTime = 0f;
    int loopCounter = 0;

    while (elapsedTime < flashTime)
    {

      // iterate elapsedTime
      elapsedTime += Time.deltaTime;

      // lerp flash amount
      currentFlashAmount = Mathf.Lerp(1f, flashSpeedCurve.Evaluate(elapsedTime), elapsedTime / flashTime);
      SetFlashAmount(currentFlashAmount);

      if (isLoop && elapsedTime >= flashTime && loopCounter < loopCount)
      {
        elapsedTime = 0f;
        loopCounter++;
      }

      yield return null;
    }


    SetFlashAmount(0);
  }

  private void SetFlashColor()
  {
    for (int i = 0; i < materials.Length; i++)
    {
      materials[i].SetColor("_FlashColor", flashColor);
    }
  }

  private void SetFlashAmount(float amount)
  {
    for (int i = 0; i < materials.Length; i++)
    {
      materials[i].SetFloat("_FlashAmount", amount);
    }
  }
}
