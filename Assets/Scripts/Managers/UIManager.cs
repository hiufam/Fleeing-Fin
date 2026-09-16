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

  private string[] statNames = {"heart", "coin", "height"};
  private string[] shieldStatName = {"shield"};

  public void StartGame()
  {
    hud.EnableStats(statNames);
  }

  public void EndGame()
  {
    gameOverScreen.Enable();

    hud.DisableStats(statNames);
  }

  public void Reset()
  {
    gameOverScreen.Disable();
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
