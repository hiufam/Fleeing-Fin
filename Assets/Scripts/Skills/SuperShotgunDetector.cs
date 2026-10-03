using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SuperShotgunDetector : MonoBehaviour
{
  public float detectionInterval = 0.6f;
  public float attackInterval = 2f;
  public float hideTimer = 1f;
  public Transform nearestObjectTransform;
  public List<GameObject> detectedGameObjects = new();

  private bool allowAttack = false;
  private bool beginAttack = false;
  private bool hidden = false;
  private float hideElapsedTime = 0f;
  private Vector2 aimDir;
  private Coroutine detectionCorountine;
  private Coroutine attackCoroutine;
  private Shotgun shotgun;
  private Color transparent = new Color(0, 0, 0, 0);

  private void OnDisable()
  {
    StopCoroutine(detectionCorountine);    
  }

  private void OnEnable()
  {
    allowAttack = false;
    detectionCorountine = StartCoroutine(DetectionRoutine());
  }

  private void Update()
  {
    if (nearestObjectTransform != null)
    {
      UpdateArmRotation();
      hideElapsedTime = 0f;
    }
    else if (!hidden)
    {
      hideElapsedTime += Time.deltaTime;

      if (hideElapsedTime > hideTimer) Hide();
    }

    if (allowAttack && !beginAttack)
    {
      StartCoroutine(AttackRoutine());
    }
  } 

  public void Init(Shotgun shotgun)
  {
    this.shotgun = shotgun;
    this.shotgun.SetHolder(gameObject.transform.parent.transform);
  }

  private void OnTriggerEnter2D(Collider2D collision)
  {
    if (collision.TryGetComponent(out ChunkObject chunkObject) && chunkObject.Type == ObjectType.Spike) return;
    if (collision.TryGetComponent(out Sweeper _)) return;

    GameObject go = collision.gameObject;

    if (!detectedGameObjects.Contains(go)) 
      detectedGameObjects.Add(go);
  }

  private void OnTriggerExit2D(Collider2D collision)
  {
    if (collision.TryGetComponent(out ChunkObject chunkObject) && chunkObject.Type == ObjectType.Spike) return;
    if (collision.TryGetComponent(out Sweeper _)) return;

    GameObject go = collision.gameObject;

    if (detectedGameObjects.Contains(go)) 
      detectedGameObjects.Remove(go);
  }

  private IEnumerator DetectionRoutine()
  {
    float elapsedTime = 0f;
    
    while (elapsedTime < detectionInterval)
    {
      elapsedTime += Time.deltaTime;

      if (elapsedTime >= detectionInterval)
      {
        GameObject go = DetectNearestObject();

        if (go != null)
        {
          allowAttack = true;          
          nearestObjectTransform = go.transform;

          Visible();
        }
        else
        {
          allowAttack = false;
          nearestObjectTransform = null;
        }
        
        elapsedTime = 0f;
      }
      yield return null;
    }
  }

  private IEnumerator AttackRoutine()
  {
    beginAttack = true;

    if (shotgun && aimDir != null)
      shotgun.Use(aimDir);

    float elapseTime = 0f;

    while (elapseTime < attackInterval)
    {
      elapseTime += Time.deltaTime;
      yield return null;
    }

    beginAttack = false;
  }

  private GameObject DetectNearestObject()
  {
    float maxDistance = float.MaxValue;
    GameObject nearest = null;

    detectedGameObjects.ForEach((go) =>
    {
      float distance = Vector2.Distance(go.transform.position, transform.position);
    
      if (distance < maxDistance)
      {
        nearest = go;
        maxDistance = distance;
      }
    });

    return nearest;
  }

  
  private void UpdateArmRotation()
  {
    aimDir = (nearestObjectTransform.position - transform.position).normalized;

    transform.right = aimDir;

    if (aimDir.x > 0)
      shotgun.spriteRenderer.flipY = false;
    else if (aimDir.x < 0)
      shotgun.spriteRenderer.flipY = true;
  }

  private void Hide()
  {
    shotgun.spriteRenderer.color = transparent;
    hidden = true;
  }

  private void Visible()
  {
    shotgun.spriteRenderer.color = Color.white;
    hidden = false;
  }
}
