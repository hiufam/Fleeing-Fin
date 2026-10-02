using UnityEngine;

public class Fishmael : MonoBehaviour
{
  public Player player;

  [Header("Attributes")]
  public float maxForce = 750f;
  public float minForce = 200f;
  public float maxInterval = 0.8f;
  public float minInterval = 0.5f;
  public float distanceTolerance = 2f;
  public float teleportDistance = 20;

  [Header("SFX")]
  public bool soundEnabled = true;
  [SerializeField] private AudioSource JumpSoundSource;
  [SerializeField] private AudioClip JumpSoundClip;

  [Header("Debug")]
  public float debugForce;
  public float debugInterval;

  [HideInInspector]
  public Transform playerTransform;
  
  private float elaspedTime = 0f;
  private Unity.Mathematics.float2 randomJumpPitch = new(1f, 2f); 
  private Rigidbody2D playerRB;
  private SpriteRenderer spriteRenderer;
  private Rigidbody2D rb;
  private Vector2 dir;
  private Vector3 end;
  private Vector3 posOffset = new Vector2(0, 0);
  
  private void Awake()
  {
    rb = GetComponent<Rigidbody2D>();
    spriteRenderer = GetComponent<SpriteRenderer>();
  }

  private void Start()
  {
    playerRB = player.GetComponent<Rigidbody2D>();
    playerTransform = player.transform;
  }

  private void FixedUpdate()
  {
    UpdateJump();
    UpdateSpriteAndRotation();
  }

  public void Initialize(Player player = null, bool soundEnabled = true)
  {
    this.soundEnabled = soundEnabled;
    this.player = player;

    playerTransform = player.transform;
    JumpSoundSource.enabled = soundEnabled;
  }

  private void UpdateJump()
  {
    if (!playerTransform) return;
    
    float dx = Random.Range(-1, 1);
    float dy = Random.Range(-1, 1);

    end = playerTransform.position + posOffset + new Vector3(dx, dy);
    dir = end - transform.position;

    float dis = Vector2.Distance(transform.position, end);
    float addedPercentage = dis / distanceTolerance;

    if (dis > teleportDistance)
    {
      TeleportToPlayer();
      elaspedTime = 0f;
    }

    float interval = addedPercentage > 3f ? minInterval : maxInterval;

    debugInterval = interval;

    if (elaspedTime > interval)
    {
      
      if (dir.y > 0 && dis > distanceTolerance)
      {

        float force = Mathf.Min(maxForce, Random.Range(minForce, maxForce) * addedPercentage);

        debugForce = force;

        rb.AddForce(dir.normalized * force);

        if (soundEnabled)
        {
          JumpSoundSource.pitch = Random.Range(1f, 1.2f);
          JumpSoundSource.Play();
        }
      }
      
      elaspedTime = 0f;
    }

    elaspedTime += Time.deltaTime;
  }

  private void UpdateSpriteAndRotation()
  {
    if (rb.linearVelocityX > 0)
    {
      spriteRenderer.flipX = false;
    }

    if (rb.linearVelocityX < 0)
    {
      spriteRenderer.flipX = true;
    }

    var angle = Vector2.SignedAngle((spriteRenderer.flipX ? -1 : 1) * Vector2.right, rb.linearVelocity);
    transform.rotation = Quaternion.Euler(new Vector3(0, 0, angle));
  }

  private void TeleportToPlayer()
  {
    transform.position = playerTransform.position; 
  }
}
