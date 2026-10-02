using UnityEngine;

public class UIManager : MonoBehaviour
{
  [Header("Stats")]
  public HeartsCount heartsCount;
  public ShieldsCount shieldsCount;

  [Header("Screens")]
  public GameObject pauseScreen;
  public GameOverScreen gameOverScreen;

  [Header("Hud")]
  public Hud hud;
  public StartTitle startTitle;

  [Header("Buttons")]
  public Button pauseButton;
  public Button profileButton;
  public Button shopButton;

  private string[] statNames = {"heart", "coin", "height"};
  private string[] shieldStatName = {"shield"};

  public void StartGame()
  {
    hud.EnableStats(statNames);

    pauseButton.gameObject.SetActive(true);
    profileButton.gameObject.SetActive(false);
    shopButton.gameObject.SetActive(false);
    startTitle.gameObject.SetActive(false);

    gameOverScreen.LoadAds();
  }

  public void EndGame()
  {
    gameOverScreen.Enable();

    hud.DisableStats(statNames);

    pauseButton.gameObject.SetActive(false);
    profileButton.gameObject.SetActive(true);
    shopButton.gameObject.SetActive(true);

    UpdateEndStats();
  }

  public void UpdateEndStats()
  {
    gameOverScreen.SetCoinText(GameManager.Instance.GetCoinCount().ToString());
    gameOverScreen.SetheightText(((int)GameManager.Instance.GetHeightCount()).ToString());
  }

  public void Reset()
  {
    gameOverScreen.Disable();
    startTitle.gameObject.SetActive(true);
  }

  public void SetHealth(int health)
  {
    heartsCount.textMesh.text = $"{health}";
  }

  public void SetShield(int count)
  {
    if (count <= 0) 
      hud.DisableStats(shieldStatName);
    else
      hud.EnableStats(shieldStatName);
    
    shieldsCount.textMesh.text = $"{count}";
  }
}
