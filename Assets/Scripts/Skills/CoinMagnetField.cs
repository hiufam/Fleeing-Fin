using UnityEngine;

public class CoinMagnetField : MonoBehaviour
{
  public float pullForce = 30f;

  private void OnTriggerEnter2D(Collider2D collision)
  {
    GameObject go = collision.gameObject;
    if (go.TryGetComponent(out Coin coin))
    {
      coin.MagnetSet(this); 
    }
  }
}
