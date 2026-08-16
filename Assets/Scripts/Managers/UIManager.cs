using UnityEngine;

public class UIManager : MonoBehaviour
{
  [Header("Stats")]
  public HeartsCount heartsCount;

  [Header("Screens")]
  public GameObject pauseScreen;
  public GameOverScreen gameOverScreen;

  public void EndGame()
  {
    gameOverScreen.Enable();
  }

  public void RestartGame()
  {
    gameOverScreen.Disable();
  }

  public void SetHealth(int health)
  {
    heartsCount.textMesh.text = $"{health}";
  }
}
