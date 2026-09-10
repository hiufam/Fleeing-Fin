using UnityEngine;

public class RocketJammerField : MonoBehaviour
{
  private Collider2D col;
  public float occurrenceChance = 0.25f;

  private void Awake()
  {
    col = GetComponent<Collider2D>();
  }


  private void OnTriggerEnter2D(Collider2D collision)
  {
    float chance = Random.value;
      
    if (chance <= occurrenceChance) return;

    GameObject go = collision.gameObject;

    if (go.TryGetComponent(out Rocket rocket))
    {
      if (!rocket.IsActivate || rocket.isJammed) return;      
      rocket.Jammed();
    }
  }

  public void ActivateField()
  {
    EnableColldier();
  }

  public void DeactivateField()
  {
    DisableColldier();
  }

  public void EnableColldier()
  {
    col.enabled = true;
  }

  public void DisableColldier()
  {
    col.enabled = false;    
  }
}
