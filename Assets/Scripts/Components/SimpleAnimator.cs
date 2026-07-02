using System;
using UnityEngine;

public class SimpleAnimator : MonoBehaviour
{
  [SerializeField] private Sprite[] frames;
  [SerializeField] private float framesPerSecond = 12f;
  [SerializeField] private SpriteRenderer spriteRenderer;
  [SerializeField] private bool isLoop = true;
  [SerializeField] private bool autoPlay = true;

  public Action onEnd;
  public Action onFramePlayed;

  private int currentFrame;
  private float timer;
  private int frameLength;

  public void Play()
  {
    timer = 0f;
    enabled = true;
  }

  void Start()
  {
    frameLength = frames.Length;
    if (!autoPlay) enabled = false;
  }

  void Update()
  {
    timer += Time.deltaTime;

    if (timer >= 1f / framesPerSecond)
    {

      timer -= 1f / framesPerSecond;
      currentFrame = (currentFrame + 1) % frameLength;
      spriteRenderer.sprite = frames[currentFrame];

      onFramePlayed?.Invoke();

      if (currentFrame == frameLength - 1 && !isLoop)
      {
        enabled = false;
        onEnd?.Invoke();
      }
    }
  }
}
