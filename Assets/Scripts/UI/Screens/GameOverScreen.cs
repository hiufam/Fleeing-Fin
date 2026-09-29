using TMPro;
using UnityEngine;

public class GameOverScreen : MonoBehaviour
{
  private static readonly int EnableHash = Animator.StringToHash("Enable");
  private static readonly int DisableHash = Animator.StringToHash("Disable");
  
  [Header("Monitization")]
  public bool allowMonitization = false;

  [Header("UI")]
  public TextMeshProUGUI coinText;
  public TextMeshProUGUI heightText;
  public ScreenBackground screenBackground;
  public RewardedAdsButton reviveButton;
  public RewardedAdsButton doubleCoinButton;

  private Animator animator;
  private Animator reviveButtonAnimator;
  private Animator doubleCoinButtonAnimator;
  private bool reviveEnable = false;
  private bool doubleEnable = false;

  private void Awake()
  {
    animator = GetComponent<Animator>();
    reviveButtonAnimator = reviveButton.GetComponent<Animator>();
    doubleCoinButtonAnimator = doubleCoinButton.GetComponent<Animator>();

    reviveButton.OnAdLoaded = EnableRevive;
    reviveButton.OnAdCompleted = GameManager.Instance.RevivePlayer;

    doubleCoinButton.OnAdLoaded = EnableDouble;
    doubleCoinButton.OnAdCompleted = GameManager.Instance.DoubleCoin;    
  }

  public void Enable()
  {
    animator.ResetTrigger(DisableHash);
    animator.SetTrigger(EnableHash);
    
    screenBackground.Enable();
  }

  public void LoadAds()
  {
    if (allowMonitization && Application.isMobilePlatform)
    {
      if (GameManager.Instance.reviveCount >= 1) 
        reviveButton.LoadAd();

      if (GameManager.Instance.doubleCoinCount >= 1) 
        doubleCoinButton.LoadAd();
    }
  }

  public void Disable()
  {
    animator.ResetTrigger(EnableHash);
    animator.SetTrigger(DisableHash);

    screenBackground.Disable();

    if (allowMonitization && Application.isMobilePlatform)
    {
      if (reviveEnable) 
        DisableRevive();
      
      if (doubleEnable) 
        DisableDouble();
    }
  }

  public void EnableRevive()
  {
    reviveButtonAnimator.ResetTrigger(DisableHash);
    reviveButtonAnimator.SetTrigger(EnableHash);

    reviveEnable = true;
  }

  public void DisableRevive()
  {
    reviveButtonAnimator.ResetTrigger(EnableHash);
    reviveButtonAnimator.SetTrigger(DisableHash);

    reviveEnable = false;
  }

  public void EnableDouble()
  {
    doubleCoinButtonAnimator.ResetTrigger(DisableHash);
    doubleCoinButtonAnimator.SetTrigger(EnableHash);  

    doubleEnable = true;
  }

  public void DisableDouble()
  {
    doubleCoinButtonAnimator.ResetTrigger(EnableHash);
    doubleCoinButtonAnimator.SetTrigger(DisableHash);

    doubleEnable = false;
  }

  public void SetCoinText(string coin)
  {
    coinText.text = coin;
  }

  public void SetheightText(string height)
  {
    heightText.text = height;
  }
}
