using System.Collections;
using UnityEngine;
using UnityEngine.Animations;

public class ShieldBubble : MonoBehaviour
{
  [Header("Attributes")]
  public float soundPlayInterval = 1f;

  [Header("Particles")]
  [SerializeField] private ParticleSystem brokenShieldParticles;

  [Header("SFX")]
  [SerializeField] private AudioSource forceFieldSoundSource;
  [SerializeField] private AudioClip shieldBrokenSoundSource;

  [Header("Object")]
  [SerializeField] private SpriteRenderer spriteRenderer;
  public bool isEnabled = false;

  private Collider2D cl;
  private RotationConstraint rotationConstraint;
  private Transform rotationRef;
  private Coroutine forceFieldSoundCoroutine;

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

    forceFieldSoundSource.enabled = false;
    // if (forceFieldSoundCoroutine != null)
    //   StopCoroutine(forceFieldSoundCoroutine);
  }

  public void Enable()
  {
    gameObject.SetActive(true);

    spriteRenderer.color = Color.white;
    isEnabled = true;

    forceFieldSoundSource.enabled = true;
    // forceFieldSoundCoroutine = StartCoroutine(ForceFieldSound());
  }

  public void SpawnBrokenShieldParticles()
  {
    Instantiate(brokenShieldParticles, transform.position, Quaternion.identity);

    SoundFXManager.instance.PlaySoundFXClip(shieldBrokenSoundSource, transform, volume: 0.5f);
  }

  private IEnumerator ForceFieldSound()
  {
    float elapsedTime = 0f;

    while (elapsedTime < soundPlayInterval)
    {
      elapsedTime += Time.deltaTime;

      if (elapsedTime >= soundPlayInterval)
      {
        forceFieldSoundSource.pitch = Random.Range(1, 1.2f);
        forceFieldSoundSource.Play();
      }

      yield return null;
    }
  }
}
