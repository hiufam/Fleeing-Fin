using UnityEngine;

public class ParticleAddedScript : MonoBehaviour
{
  public bool noRotation = false;
  public Quaternion defaultRotation;

  void Start()
  {
    enabled = false;
    if (noRotation && defaultRotation != null)
    {
      enabled = true;
    }  
  }

  void Update()
  {
    if (noRotation && defaultRotation != null)
    {
      transform.rotation = defaultRotation;
    }
  }
}
