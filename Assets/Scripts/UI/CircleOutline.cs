using System.Linq;
using UnityEngine;

public class CircleOutline : MonoBehaviour
{
  public Vector2 center;
  public int segmentsCount;
  public float radius;
  public Color color;
  public float spinSpeed = 20f;
  public Transform parentTransform;

  public LineRenderer lineRendererPrefab;
  private LineRenderer[] lineRenderers;
  private Transform mTransform;

  void Start()
  {
    mTransform = transform;
    RenderDetectionOutline(parentTransform.position, segmentsCount, radius, color);
  }

  void Update()
  {
    if (spinSpeed != 0)
    {
      transform.RotateAround(mTransform.position, Vector3.forward, spinSpeed * Time.deltaTime);
    }
  }

  public void SetColor(Color color)
  {
    if (lineRenderers.Length > 0)
    {
      foreach (LineRenderer lineRenderer in lineRenderers)
      {
        lineRenderer.startColor = color;
        lineRenderer.endColor = color;
      }
    }
  }

  public void RenderDetectionOutline(Vector2 center, int n, float radius, Color color)
  {
    float anglePerSegment = 2f * Mathf.PI / n;
    float offsetAngle = (Mathf.PI - (Mathf.PI - anglePerSegment) / 2) * Mathf.Rad2Deg;

    lineRenderers = new LineRenderer[n];

    for (int i = 0; i < n; i++)
    {
      float angle = anglePerSegment * i;
      float x = center.x + radius * Mathf.Cos(angle);
      float y = center.y + radius * Mathf.Sin(angle);
      Vector2 linePosition = new Vector2(x, y);
      
      LineRenderer line = Instantiate(lineRendererPrefab, linePosition, Quaternion.identity);
      
      line.transform.SetParent(transform);
      line.transform.eulerAngles = new Vector3(0, 0, angle * Mathf.Rad2Deg + offsetAngle);
      line.startColor = color;
      line.endColor = color;

      lineRenderers[i] = line;
    }
  }
}