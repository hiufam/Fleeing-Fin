using UnityEngine;

public class UIManager : MonoBehaviour
{
  [Header("Stats")]
  public HeartsCount heartsCount;

  [Header("Screens")]
  public GameObject pauseScreen;
  public GameOverScreen gameOverScreen;

  [Header("Hud")]
  public Hud hud;

  private string[] statNames = {"heart", "coin", "height"};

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
}
