using UnityEngine;

public class CoinMagnet : Skill
{
  public float magnetRadius = 4;
  public override SkillType SkillType => SkillType.CoinMagnet;

  private GameObject magneticField;

  private void OnDisable()
  {
    if (magneticField != null && magneticField.TryGetComponent(out CoinMagnetField coinMagnetField))
    {
      coinMagnetField.gameObject.SetActive(false);
    }
  }

  private void OnEnable()
  {
    if (magneticField != null && magneticField.TryGetComponent(out CoinMagnetField coinMagnetField))
    {
      coinMagnetField.gameObject.SetActive(true);
    }
  }

  // Distance between objects will not be taken into account when applied pull force
  public override void Activate()
  { 
    if (magneticField == null && !skillActivated)
    {
      skillActivated = true;
      CreateMagneticField();
    }
  }

  public override void Deactivate()
  {
    if (magneticField != null && skillActivated)
    {
      skillActivated = false;
      DestroyMagneticField();
    }
  }

  private void CreateMagneticField()
  {
    magneticField = new GameObject("Coin Magnet");

    LayerMask includeLayers = LayerMask.GetMask("Default");
    LayerMask excludeLayers = ~includeLayers;

    CircleCollider2D fieldCircle = magneticField.AddComponent<CircleCollider2D>();
    
    fieldCircle.radius = magnetRadius;
    fieldCircle.isTrigger = true;

    fieldCircle.includeLayers = includeLayers;
    fieldCircle.excludeLayers = excludeLayers;

    Rigidbody2D rb = magneticField.AddComponent<Rigidbody2D>();

    rb.bodyType = RigidbodyType2D.Kinematic;

    magneticField.AddComponent<CoinMagnetField>();

    magneticField.transform.SetParent(gameObject.transform);
    magneticField.transform.localPosition = Vector2.zero;
  }

  private void DestroyMagneticField()
  {
    Destroy(magneticField.gameObject);
    magneticField = null;
  }
}