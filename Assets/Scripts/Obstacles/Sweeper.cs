using Unity.Collections;
using UnityEngine;

public struct SweeperData
{
  public bool isClockwise;
}


public class Sweeper : ChunkObject
{
  public GameObject plasmaBeam;
  public GameObject leftPlasmaBox;
  public GameObject rightPlasmaBox;  

  public bool isSpin = false;
  public bool isClockwise = true;
  public int minLength = 5;
  public int maxLength = 7;

  public float minSpinSpeed = 10f;
  public float maxSpinSpeed = 30f;

  private float spinSpeed;
  private int spinDirection = 1;

  public override ObjectType Type =>  ObjectType.Sweeper;
  public override Chunk Chunk {get; set;}

  public override object GetData()
  {
    return new SweeperData ()
    {
      isClockwise = isClockwise
    };
  }

  public override void LoadData(object data)
  {
    SweeperData sweeperData = (SweeperData)data;
    isClockwise = sweeperData.isClockwise;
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
  }

  void Update()
  {
    transform.RotateAround(transform.position, spinDirection * Vector3.forward, spinSpeed * Time.deltaTime);
  }
}
