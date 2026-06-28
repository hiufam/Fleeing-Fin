using Unity.VisualScripting;
using UnityEditor.Tilemaps;
using UnityEngine;

public class FakeShadow : MonoBehaviour
{
  [SerializeField] private float height = 0.5f;
  [SerializeField] private Transform parentTransform;
  [SerializeField] private Vector2 castedDirection = new Vector2(1, -1).normalized;

  private Transform pTransform;
  private SpriteRenderer spriteRenderer;

  void Start()
  {
    pTransform = transform;
    spriteRenderer = GetComponent<SpriteRenderer>();

    castedDirection = castedDirection.normalized;
    UpdateShadowLocation();
  }

  public void UpdateShadowLocation(bool flipX = false, bool flipY = false)
  {
    Vector2 shadowPositon = (Vector2)parentTransform.position + castedDirection * height;
    pTransform.position = shadowPositon;

    spriteRenderer.flipX = flipX;
    spriteRenderer.flipY = flipY;    
  }
}
