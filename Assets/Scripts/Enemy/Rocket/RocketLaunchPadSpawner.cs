using UnityEngine;

public class RocketLaunchPadSpawner : MonoBehaviour, IObserver
{

  [Header("Object")]
  public Player player;
  public float spawnOffsetX = 100f;
  public float spawnOffsetY = 100f; 
  public float spawnInternal = 1f;
  public RectTransform destinationArea;
  public RocketLaunchPadPool rocketLaunchPadPool;

  private bool gameStart = false;
  private float verticalRange;
  private float horizontalRange;
  private float spawnTimer = 0f;

  private GameManager gameManager;


  void Start()
  {
    gameManager = GameManager.Instance;
    gameManager.Attach(this);

    rocketLaunchPadPool = EnemeyObjectPool.Instance.rocketLaunchPadPool;

    verticalRange =  destinationArea.rect.height / 2;
    horizontalRange = destinationArea.rect.width / 2;
  }

  void Update()
  {
    if (!gameStart) return;

    UpdatePosition();
    UpdateSpawnTimer();
  }

  private void UpdatePosition()
  {
    transform.position = player.transform.position;
  }

  private void UpdateSpawnTimer()
  {
    spawnTimer += Time.deltaTime;

    if (spawnTimer > spawnInternal)
    {
      Vector2[] pos = ChooseDestination();

      Vector2 spawnPos = pos[0];
      Vector2 des = pos[1];
      
      if (des != null && spawnPos != null)
      {
        RocketLaunchPad go = (RocketLaunchPad)rocketLaunchPadPool.pool.Get();

        go.transform.position = spawnPos;
        go.transform.SetParent(gameObject.transform);
        go.SetDestination(des);
        go.onDespawn = () =>
        {
          rocketLaunchPadPool.pool.Release(go);
        };
      }
      
      spawnTimer = 0f;
    }
  }

  private Vector2[] ChooseDestination()
  {
    bool isHorizontal = Random.Range(0, 2) > 0 ? true : false;
    if (isHorizontal)
    {
      float delta = Random.Range(0, 2) > 0 ? -horizontalRange : horizontalRange;
      float beta = Random.Range(-verticalRange, verticalRange);

      float x = destinationArea.localPosition.x + delta; 
      float y = destinationArea.localPosition.y + beta;

      float spawnX = destinationArea.position.x + delta + (delta > 0 ? spawnOffsetX : -spawnOffsetX);
      float spawnY = destinationArea.position.y + beta;

      return new Vector2[] {new Vector2(spawnX, spawnY), new Vector2(x, y)};
    }
    else
    {
      float delta = Random.Range(-horizontalRange, horizontalRange);

      float x = destinationArea.localPosition.x + delta;
      float y = destinationArea.localPosition.y + destinationArea.rect.height / 2;

      float spawnX = destinationArea.position.x + delta;
      float spawnY = destinationArea.position.y + destinationArea.rect.height / 2 + spawnOffsetY;

      return new Vector2[] {new Vector2(spawnX, spawnY), new Vector2(x, y)};
    }
  }

  public void ObserserUpdate(IObserverableSubject subject)
  {
    GameManager gameManager = (GameManager)subject;
    gameStart = gameManager.gameStart;
  }
}
