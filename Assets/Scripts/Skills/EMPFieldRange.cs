using System.Collections;
using UnityEngine;

public class EMPFieldRange : MonoBehaviour
{
  public float fieldInterval = 5f;
  private Animation ani;
  private Collider2D col;

  [Header("SFX")]
  [SerializeField] private AudioSource pulseSoundSource;

  private Coroutine fieldInstance;

  private void Awake()
  {
    ani = GetComponent<Animation>();
    col = GetComponent<Collider2D>();
  }


  private void OnTriggerEnter2D(Collider2D collision)
  {
    GameObject go = collision.gameObject;
    if (go.TryGetComponent(out ChunkObject enemy))
    {
      enemy.Destruct();
    }
  }

  public void ActivateField()
  {
    EnableColldier();
    fieldInstance = StartCoroutine(GenerateField());
  }

  public void DeactivateField()
  {
    DisableColldier();
    StopCoroutine(fieldInstance);
  }

  public void EnableColldier()
  {
    col.enabled = true;
  }

  public void DisableColldier()
  {
    col.enabled = false;    
  }

  private IEnumerator GenerateField()
  {
    float elapseTime = 0f;

    while (elapseTime < fieldInterval)
    {
      elapseTime += Time.deltaTime;

      if (elapseTime >= fieldInterval)
      {
        ani.Play();
        pulseSoundSource.Play();

        elapseTime = 0f;
      }

      yield return null;
    }
  }
}
