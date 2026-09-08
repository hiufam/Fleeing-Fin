
using UnityEngine;

public class EMPField : Skill
{
  public EMPFieldRange fieldRangePrefab; 
  private EMPFieldRange fieldRange;

  public void Start()
  {
    fieldRangePrefab = GameManager.Instance.EMPFieldRangePrefab;
  }

  public override void Activate()
  {
    base.Activate();

    fieldRange = Instantiate(fieldRangePrefab, Vector3.zero, Quaternion.identity, gameObject.transform);

    if (fieldRange != null)
    {
      fieldRange.transform.localPosition = Vector3.zero;
      fieldRange.gameObject.SetActive(true);
      fieldRange.ActivateField();
    }
  }

  public override void Deactivate()
  {
    base.Deactivate();

    if (fieldRange != null)
    {
      fieldRange.DeactivateField();
      Destroy(fieldRange.gameObject);      
    }
  }
}
