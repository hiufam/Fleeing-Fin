using UnityEngine;
using UnityEngine.Animations;

public class ShieldBubble : MonoBehaviour
{
  [Header("Particles")]
  [SerializeField] private ParticleSystem brokenShieldParticles;

  [Header("Object")]
  [SerializeField] private SpriteRenderer spriteRenderer;
  public bool isEnabled = false;

  private Collider2D cl;
  private RotationConstraint rotationConstraint;
  private Transform rotationRef;

  private GameManager gameManager;

  void Awake()
  {
    rotationConstraint = GetComponent<RotationConstraint>();

    gameManager = GameManager.Instance;

    rotationRef = gameManager.rotationConstraint;

    ConstraintSource constraintSource = new()
    {
      sourceTransform = rotationRef,
      weight = 1,
    };

    rotationConstraint.SetSource(0, constraintSource);
  }

  void Start()
  {
    Disable();
  }

  public void Disable()
  {
    gameObject.SetActive(false);

    spriteRenderer.color = new Color(0, 0, 0, 0);
    isEnabled = false;
  }

  public void Enable()
  {
    gameObject.SetActive(true);

    spriteRenderer.color = Color.white;
    isEnabled = true;
  }

  public void SpawnBrokenShieldParticles()
  {
    Instantiate(brokenShieldParticles, transform.position, Quaternion.identity);
  }
}
