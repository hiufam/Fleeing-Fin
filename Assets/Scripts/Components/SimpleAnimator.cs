using System;
using UnityEngine;

public class SimpleAnimator : MonoBehaviour
{
  [SerializeField] private float framesPerSecond = 12f;
  [SerializeField] private SpriteRenderer spriteRenderer;
  [SerializeField] private bool isLoop = true;
  [SerializeField] private bool autoPlay = true;
  public Sprite[] frames;

  public Action onEnd;
  public Action onFramePlayed;

  private int currentFrame;
  private float timer;
  private int frameLength;

  public void Stop()
  {
    enabled = false;
    timer = 0f;    
  }

  public void Play()
  {
    timer = 0f;
    enabled = true;
  }

  public void ResetAndPlay(int startFrame = 0)
  {
    timer = 0f;
    currentFrame = startFrame;
    spriteRenderer.sprite = frames[currentFrame];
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
