using UnityEngine;

public class CustomCamera : MonoBehaviour
{
  [SerializeField] private Player player;

  void Update()
  {
    transform.position = new (player.transform.position.x, player.transform.position.y, -10);
  } 
}