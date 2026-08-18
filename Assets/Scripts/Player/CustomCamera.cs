using UnityEngine;

public class CustomCamera : MonoBehaviour
{
  [SerializeField] private Player player;

  private GameObject target;

  void Update()
  { 
    Move();
  } 

  public void StopFollow()
  {
    target = null;
  }

  public void StartFollow(GameObject gameObject)
  {
    target = gameObject;
  }

  public void Move()
  {
    if (target == null) return;
    transform.position = new (target.transform.position.x, target.transform.position.y, -10);
  }
}