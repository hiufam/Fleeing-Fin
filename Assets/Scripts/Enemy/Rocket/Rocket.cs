using UnityEngine;

public class Rocket : MonoBehaviour
{
  public float speed = 2f;
  public Vector2 direction = Vector2.right;

  void FixedUpdate()
  {
    transform.position = (Vector2)transform.position + speed * Time.deltaTime * direction;
  }
} 
