using UnityEngine;

public class SimpleAnimator : MonoBehaviour
{
  [SerializeField] private Sprite[] frames;
  [SerializeField] private float framesPerSecond = 12f;
  [SerializeField] private SpriteRenderer spriteRenderer;

  private int currentFrame;
  private float timer;

  void Update()
  {
    timer += Time.deltaTime;

    if (timer >= 1f / framesPerSecond)
    {
      timer -= 1f / framesPerSecond;
      currentFrame = (currentFrame + 1) % frames.Length;
      spriteRenderer.sprite = frames[currentFrame];
    }
  }
}
