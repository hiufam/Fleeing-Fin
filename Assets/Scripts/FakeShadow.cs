using Unity.VisualScripting;
using UnityEngine;

public class FakeShadow : MonoBehaviour
{
  [SerializeField] private float height = 0.5f;
  [SerializeField] private Transform parentTransform;
  [SerializeField] private Vector2 castedDirection = new Vector2(1, -1).normalized;

  private Transform pTransform;

  void Start()
  {
    pTransform = transform;
    castedDirection = castedDirection.normalized;
    UpdateShadowLocation();
  }

  public void UpdateShadowLocation()
  {
    Vector2 shadowPositon = (Vector2)parentTransform.position + castedDirection * height;
    pTransform.position = shadowPositon;
  }
}
