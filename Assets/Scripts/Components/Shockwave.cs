using System.Collections;
using System.Linq.Expressions;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

// Source: https://www.youtube.com/watch?v=-spc1GJAtLY
public class Shockwave : MonoBehaviour
{
  [SerializeField] private float shockWaveTime = 0.75f;  
  private Coroutine shockwaveCoroutine;
  private Material material;
  private CircleCollider2D col2d;
  private static int waveDistanceFromCenter = Shader.PropertyToID("_WaveDistanceFromCenter");

  void Awake()
  {
    material = GetComponent<SpriteRenderer>().material;
    col2d = GetComponent<CircleCollider2D>();
  }

  void OnTriggerEnter2D(Collider2D collision)
  {
    float forceValue = 1000f;
    float torqueValue = 200f;

    Vector2 forceDirection = (collision.transform.position - transform.position).normalized;
    GameObject go = collision.gameObject;
    Transform goT = go.transform;

    if (go.TryGetComponent(out ChunkObject chunkObject))
    {
      if (chunkObject.Type == ObjectType.NPC)
      {
        ((NPC)chunkObject).Destruct();
      }
      else
      {
        chunkObject.DisableChunkObject();  
      }
    }

    if (go.TryGetComponent(out Rigidbody2D rb))
    {
      rb.AddForce(forceValue * forceDirection);
      rb.AddTorque(goT.localScale.x * torqueValue);
    }

  }

  public void CallShockWave()
  {
    gameObject.SetActive(true);
    shockwaveCoroutine = StartCoroutine(ShockWaveAction(-0.1f, 1f));
  }

  private IEnumerator ShockWaveAction(float startPos, float endPos)
  {
    material.SetFloat(waveDistanceFromCenter, startPos);
    
    float lerpedAmount = 0f;
    float elapsedTime = 0f;

    while (elapsedTime < shockWaveTime)
    {
      elapsedTime += Time.deltaTime;
      lerpedAmount = Mathf.Lerp(startPos, endPos, elapsedTime / shockWaveTime);

      material.SetFloat(waveDistanceFromCenter, lerpedAmount);
      col2d.radius = lerpedAmount / 2 + 0.1f;

      yield return null;
    }

    gameObject.SetActive(false);
  }
}
