using System.Collections;
using TMPro;
using Unity.Mathematics;
using UnityEngine;

public class StartTitle : MonoBehaviour
{
  [SerializeField] private AnimationCurve animationCurve;

  private TextMeshProUGUI title;
  private Color currentColor = new Color(255, 255, 255, 0);
  private Coroutine pulsatingRoutine;

  private void Awake()
  {
    title = GetComponent<TextMeshProUGUI>();
  }

  private void OnDisable()
  {
    if (pulsatingRoutine != null)
      StopCoroutine(pulsatingRoutine);
  }

  private void OnEnable()
  {
    pulsatingRoutine = StartCoroutine(Pulsating());
  }

  private IEnumerator Pulsating()
  {
    float elapsedTime = 0f;

    while (elapsedTime < 1f)
    {
      elapsedTime +=  Time.deltaTime;

      if (elapsedTime >= 1f)
        elapsedTime = 0f;

      float value = animationCurve.Evaluate(elapsedTime);
      currentColor = new Color(255, 255, 255, value);

      title.color = currentColor;

      yield return null;
    }

  }
}
