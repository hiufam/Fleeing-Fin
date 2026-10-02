using UnityEngine;

public class Spike : ChunkObject
{
  [Header("Attributes")]
  public float damage = 1f;
  
  [Header("SFX")]
  public AudioSource electricitySoundSource;

  [Header("Misc")]
  public Sprite disabledSprite;

  private SimpleAnimator simpleAnimator;
  private SpriteRenderer spriteRenderer;

  public override ObjectType Type => ObjectType.Spike;

  #region Data Fetching
  public override object GetData()
  {
    return new () {};
  }
  public override void LoadData(object data)
  {
  }

  public override void LoadInitData(object data)
  {
  }
  #endregion

  #region Object Creation
  private void Awake()
  {
    spriteRenderer = GetComponent<SpriteRenderer>();
    simpleAnimator = GetComponent<SimpleAnimator>();
  }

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

  private void OnTriggerEnter2D(Collider2D collision)
  {
    if (!chunkObjectActive) return;

    GameObject gameObject = collision.gameObject;
    Hit(gameObject);
  }
  #endregion

  #region Overridens
  public override void DisableChunkObject()
  {
    base.DisableChunkObject();
  }

  public override void EnableChunkObject()
  {
    base.EnableChunkObject();

    Init();
  }

  public void Init()
  {
    electricitySoundSource.enabled = true;
    simpleAnimator.Play();
  }

  public override void EnableSound()
  {
    base.EnableSound();
    
    if (chunkObjectActive)
      electricitySoundSource.enabled = true;
  }

  public override void DisableSound()
  {
    base.DisableSound();
    electricitySoundSource.enabled = false;
  }

  public override void Destruct()
  {
    base.Destruct();

    simpleAnimator.Stop();
    spriteRenderer.sprite = disabledSprite;
    
    electricitySoundSource.enabled = false;

    DisableChunkObject();
  }
  #endregion

  private void Hit(GameObject gameObject)
  {
    if (gameObject.TryGetComponent(out HealthComponent healthComponent))
    {
      healthComponent.AffectHealth(-damage, this.gameObject);
    }
  }
}
