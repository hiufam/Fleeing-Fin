using Unity.Mathematics;
using UnityEngine;

public class ChallengeArea : MonoBehaviour
{
  [SerializeField] private Shredder shredderLeft;
  [SerializeField] private Shredder shredderRight;
  public bool isContaining = false;

  private Player player;

  void Start()
  {
    player = Player.GetPlayers()[0];
  }

  void Update()
  {
    UpdatePosition();
  }

  public void EnableContainment()
  {
    Vector2 placement = new Vector2(4, 0);
    isContaining = true;

    shredderLeft.direction = Vector2.right;
    shredderLeft.gameObject.SetActive(true);
    shredderLeft.SetDestination(placement * -1);

    shredderRight.gameObject.SetActive(true);
    shredderRight.direction = Vector2.left;
    shredderRight.SetDestination(placement);
  }

  public void RemoveContainment()
  {
    Vector2 tempPlacement = new Vector2(50, 0);
    Vector2 originPlacement = new Vector2(12, 0);

    shredderLeft.direction = Vector2.left;
    shredderLeft.SetDestination(tempPlacement * -1, () =>
    {
      shredderLeft.gameObject.SetActive(false);
      shredderLeft.transform.localPosition = originPlacement * -1;
      isContaining = false;
    });

    shredderRight.direction = Vector2.right;
    shredderRight.SetDestination(tempPlacement, () =>
    {
      shredderRight.gameObject.SetActive(false);
      shredderRight.transform.localPosition = originPlacement;
      isContaining = false;
    });
  }

  private void UpdatePosition()
  {
    if (isContaining)
    {
      transform.position = new Vector2(transform.position.x, player.transform.position.y);
    }
    else
    {
      transform.position = player.transform.position;
    }
  }
}
