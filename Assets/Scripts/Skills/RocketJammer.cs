using UnityEngine;

public class RocketJammer : Skill
{
  public override SkillType SkillType { get => SkillType.RocketJammer; }
  
  public RocketJammerField fieldPrefab; 
  private RocketJammerField field;

  public void Start()
  {
    fieldPrefab = GameManager.Instance.RocketJammerFieldPrefab;
  }


  public override void Activate()
  {
    base.Activate();

    field = Instantiate(fieldPrefab, Vector3.zero, Quaternion.identity, gameObject.transform);

    if (field != null)
    {
      field.transform.localPosition = Vector3.zero;
      field.gameObject.SetActive(true);
      field.ActivateField();
    }
  }

  public override void Deactivate()
  {
    base.Deactivate();
    
    if (field != null)
    {
      field.DeactivateField();
      Destroy(field.gameObject);      
    }
  }
}
