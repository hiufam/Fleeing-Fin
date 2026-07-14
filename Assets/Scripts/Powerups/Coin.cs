using UnityEngine;

public class Coin : Powerup
{
  [SerializeField] private SimpleAnimator simpleAnimator;

  public override ObjectType Type => ObjectType.Coin;
  public override PowerupType PowerupType => PowerupType.Coin;

  private int totalFrames;

  void Awake()
  {
    totalFrames = simpleAnimator.frames.Length;
  }

  public void SetupAnimator(int posX)
  {
    simpleAnimator.ResetAndPlay(Mathf.Abs(posX) % (totalFrames - 1));
  }
}
