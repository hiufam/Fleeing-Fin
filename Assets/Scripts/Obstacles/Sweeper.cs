using Unity.Collections;
using UnityEngine;

public struct SweeperData
{
  public bool isClockwise;
  public bool leftPlasmaoBoxDisable;
  public bool rightPlasmaBoxtDisable;
  public float rotationZ;
  public float rotationW;

}


public class Sweeper : ChunkObject
{
  public GameObject plasmaBeam;
  public PlasmaBox leftPlasmaBox;
  public PlasmaBox rightPlasmaBox;  

  public AnimationCurve finalRotateCurve;
  public bool isSpin = false;
  public bool isClockwise = true;
  public int minLength = 5;
  public int maxLength = 7;

  public float minSpinSpeed = 10f;
  public float maxSpinSpeed = 30f;

  private float spinSpeed;
  private int spinDirection = 1;
  private bool finalSpin = false;

  public override ObjectType Type =>  ObjectType.Sweeper;
  public override Chunk Chunk {get; set;}

  public override object GetData()
  {
    return new SweeperData ()
    {
      isClockwise = isClockwise,
      leftPlasmaoBoxDisable = leftPlasmaBox.isDisabled,
      rightPlasmaBoxtDisable = rightPlasmaBox.isDisabled,
      rotationZ = transform.rotation.z,
      rotationW = transform.rotation.w,
    };
  }

  public override void LoadData(object data)
  {
    SweeperData sweeperData = (SweeperData)data;
    isClockwise = sweeperData.isClockwise;

    if (sweeperData.leftPlasmaoBoxDisable || sweeperData.rightPlasmaBoxtDisable)
    {
      Disable();
    }

    transform.rotation = new Quaternion(0, 0, sweeperData.rotationZ, sweeperData.rotationW);
  }

  void Awake()
  {
    if (leftPlasmaBox.TryGetComponent(out HealthComponent healthComponent))
    {
      healthComponent.OnNoHealth += () => {
        RemoveFromChunk();
        Disable();
        finalSpin = true;
      };
    }

    if (rightPlasmaBox.TryGetComponent(out HealthComponent healthComponent2))
    {
      healthComponent2.OnNoHealth += () =>
      {
        RemoveFromChunk();
        Disable();
        finalSpin = true;
      };
    }
  }

  void Start()
  { 
    if (!isClockwise)
    {
      spinDirection = -1;
    }
    spinSpeed = Random.Range(minSpinSpeed, maxSpinSpeed);

    // Setting sprites positions
    plasmaBeam.transform.position = transform.position;
    SpriteRenderer plasmaSprite = plasmaBeam.GetComponent<SpriteRenderer>();

    int plasmaLength = Random.Range(minLength, maxLength);
    plasmaSprite.size = new Vector2(plasmaLength, plasmaSprite.size.y);

    float plasmaBoxOffset = 0.70f;
    leftPlasmaBox.transform.localPosition = new Vector2(-(plasmaLength / 2f + plasmaBoxOffset), 0);
    rightPlasmaBox.transform.localPosition = new Vector2(plasmaLength / 2f + plasmaBoxOffset, 0);
  
    // Add trigger collider to plasma beam
    BoxCollider2D boxCollider2D = plasmaBeam.AddComponent<BoxCollider2D>();
    boxCollider2D.isTrigger = true;
    boxCollider2D.size = new Vector2(plasmaSprite.size.x, plasmaSprite.size.y);

    LayerMask mask = LayerMask.GetMask("Player");

    boxCollider2D.includeLayers = mask;
    boxCollider2D.excludeLayers = ~mask;
  }

  private float finalSpeedTime;

  void Update()
  {
    if (isSpin)
    {
      transform.RotateAround(transform.position, spinDirection * Vector3.forward, spinSpeed * Time.deltaTime);
    }

    // Source: https://www.loekvandenouweland.com/content/using-AnimationCurve-and-Vector3.Lerp-to-animate-an-object-in-unity.html
    if (finalSpin)
    {
      finalSpeedTime += Time.deltaTime;
      float finalSpinSpeed = Mathf.Lerp(spinSpeed, 0, finalRotateCurve.Evaluate(finalSpeedTime));

      transform.RotateAround(transform.position, spinDirection * Vector3.forward, finalSpinSpeed * Time.deltaTime);

      if (finalSpinSpeed <= 0) finalSpin = false;
    }
  }

  private void Disable()
  {
    if (!leftPlasmaBox.isDisabled)
    {
      leftPlasmaBox.Disable();
    }
    
    if (!rightPlasmaBox.isDisabled)
    {
      rightPlasmaBox.Disable();
    }

    if (plasmaBeam != null)
    {
      plasmaBeam.SetActive(false);
    }

    isSpin = false;
  }
}
