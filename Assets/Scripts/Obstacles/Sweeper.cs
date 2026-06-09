using UnityEngine;

public class Sweeper : MonoBehaviour
{
  public bool isSpin = false;
  public bool isClockwise = true;

  public float minSpinSpeed = 10f;
  public float maxSpinSpeed = 30f;

  private float spinSpeed;
  private int spinDirection = 1;

  void Start()
  { 
    if (!isClockwise)
    {
      spinDirection = -1;
    }
    spinSpeed = Random.Range(minSpinSpeed, maxSpinSpeed);
  }

  void Update()
  {
    transform.RotateAround(transform.position, spinDirection * Vector3.forward, spinSpeed * Time.deltaTime);
  }
}
