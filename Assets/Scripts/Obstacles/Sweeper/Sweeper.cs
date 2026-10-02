using System;
using TMPro;
using Unity.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.PlayerLoop;

public struct SweeperData
{
  public bool isClockwise;
  public bool leftPlasmaoBoxDisable;
  public bool rightPlasmaBoxtDisable;
  public float leftPlasmaBoxHealth;
  public float rightPlasmaBoxHealth;

  public float rotationZ;
  public float rotationW;

}


public class Sweeper : ChunkObject
{
  public bool isClockwise = true;
  

  [Header("Components")]
  public GameObject plasmaBeam;
  public PlasmaBox leftPlasmaBox;
  public PlasmaBox rightPlasmaBox;

  [Header("Attributes")]
  public AnimationCurve finalRotateCurve;
  public bool isSpin = false;
  public int minLength = 5;
  public int maxLength = 7;
  public float minSpinSpeed = 10f;
  public float maxSpinSpeed = 30f;

  [Header("SFX")]
  [SerializeField] private AudioSource electricalAudioSource;


  [Header("Debugging")]
  public TextMeshPro healthText;
  public TextMeshPro idText;

  private float spinSpeed;
  private int spinDirection = 1;
  private bool finalSpin = false;
  private float finalSpeedTime;
  private Collider2D cl;

  public override ObjectType Type =>  ObjectType.Sweeper;

  private void Awake()
  {
    cl = GetComponent<Collider2D>();

    if (leftPlasmaBox.TryGetComponent(out HealthComponent healthComponent)) {
      healthComponent.OnNoHealth += Destruct;
    }

    if (rightPlasmaBox.TryGetComponent(out HealthComponent healthComponent2)) {
      healthComponent2.OnNoHealth += Destruct;
    }

    leftPlasmaBox.onDespawn = () =>
    {
      leftPlasmaBox.SpawnDebrisParticles();
      if (!gameObject.activeSelf) return;
      RemoveFromPool();
    };

    rightPlasmaBox.onDespawn = () =>
    {
      rightPlasmaBox.SpawnDebrisParticles();
      if (!gameObject.activeSelf) return;
      RemoveFromPool();
    };
  }

  #region Data Fetching  
  public override void LoadData(object data)
  {
    SweeperData sweeperData = (SweeperData)data;
    isClockwise = sweeperData.isClockwise;
    
    leftPlasmaBox.SetHealth(sweeperData.leftPlasmaBoxHealth);
    rightPlasmaBox.SetHealth(sweeperData.rightPlasmaBoxHealth);

    if (sweeperData.leftPlasmaoBoxDisable || sweeperData.rightPlasmaBoxtDisable)
    {
      DisableChunkObject();
    }

    transform.rotation = new Quaternion(0, 0, sweeperData.rotationZ, sweeperData.rotationW);
  }

  public override void LoadInitData(object data)
  {
    if (data == null) return;
    SweeperVariantDataScriptable dataScriptable = (SweeperVariantDataScriptable)data;

    isClockwise = dataScriptable.isClockwise;

    // Init from given data
    spinDirection = !isClockwise ? -1 : 1;
  }

  public override object GetData()
  {
    return new SweeperData ()
    {
      isClockwise = isClockwise,
      leftPlasmaoBoxDisable = leftPlasmaBox.isDisabled,
      rightPlasmaBoxtDisable = rightPlasmaBox.isDisabled,
      rotationZ = transform.rotation.z,
      rotationW = transform.rotation.w,
      leftPlasmaBoxHealth = leftPlasmaBox.GetHealth(),
      rightPlasmaBoxHealth = rightPlasmaBox.GetHealth(),
    };
  }
  #endregion

  #region Object Creation
  private void Start()
  {
    StartChunkObject();
  }

  private void OnEnable()
  {
    EnableChunkObject();
  }

  private void OnDisable()
  {
    DisableChunkObject();
  }

  private void Update()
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
  
    // Debugging
    healthText.text = string.Format("{0}/{1}", leftPlasmaBox.GetHealth(), rightPlasmaBox.GetHealth());
    idText.text = gameObject.GetEntityId().ToString();
  }
  #endregion


  #region Overridens 
  public override void StartChunkObject()
  {
    base.StartChunkObject();
    
    spinSpeed = UnityEngine.Random.Range(minSpinSpeed, maxSpinSpeed);

    // Setting sprites positions
    plasmaBeam.transform.position = transform.position;
    SpriteRenderer plasmaSprite = plasmaBeam.GetComponent<SpriteRenderer>();

    int plasmaLength = UnityEngine.Random.Range(minLength, maxLength);
    plasmaSprite.size = new Vector2(plasmaLength, plasmaSprite.size.y);

    float plasmaBoxOffset = 0.70f;
    Vector2 leftPos = new Vector2(-(plasmaLength / 2f + plasmaBoxOffset), 0);
    Vector2 rightPos = new Vector2(plasmaLength / 2f + plasmaBoxOffset, 0);
    
    leftPlasmaBox.transform.localPosition = leftPos;
    rightPlasmaBox.transform.localPosition = rightPos;

    leftPlasmaBox.initLocalPosition = leftPos;
    rightPlasmaBox.initLocalPosition = rightPos;

    // Add trigger collider to plasma beam
    BoxCollider2D boxCollider2D = plasmaBeam.AddComponent<BoxCollider2D>();
    boxCollider2D.isTrigger = true;
    boxCollider2D.size = new Vector2(plasmaSprite.size.x, plasmaSprite.size.y);

    LayerMask mask = LayerMask.GetMask("Player");

    boxCollider2D.includeLayers = mask;
    boxCollider2D.excludeLayers = ~mask;
  }

  public override void EnableChunkObject()
  {
    base.EnableChunkObject();

    isSpin = true;
    spinDirection = !isClockwise ? -1 : 1;

    plasmaBeam.SetActive(true);
    leftPlasmaBox.gameObject.SetActive(true);
    rightPlasmaBox.gameObject.SetActive(true);

    electricalAudioSource.gameObject.SetActive(true);

    cl.enabled = true;
  }

  public override void DisableChunkObject()
  {
    base.DisableChunkObject();
  }

  public override void EnableSound()
  {
    base.EnableSound();

    if (chunkObjectActive)
      electricalAudioSource.enabled = true;
  }

  public override void DisableSound()
  {
    base.DisableSound();
    electricalAudioSource.enabled = false;
  }

  public override void Destruct()
  {
    base.Destruct();

    if (!leftPlasmaBox.isDisabled) 
      leftPlasmaBox.Disable();
    
    if (!rightPlasmaBox.isDisabled) 
      rightPlasmaBox.Disable();
    
    if (plasmaBeam) 
      plasmaBeam.SetActive(false);

    isSpin = false;
    finalSpin = true;

    electricalAudioSource.gameObject.SetActive(false);
    cl.enabled = false;

    RemoveFromChunk();

    DisableChunkObject();
  }
  #endregion
}
