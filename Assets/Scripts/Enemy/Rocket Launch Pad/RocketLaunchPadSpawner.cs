using UnityEngine;

public class RocketLaunchPadSpawner : MonoBehaviour
{
  [Header("Object")]
  public Player player;
  public float spawnInterval = 1f;
  public bool isSpawning = false;
  public float spawnOffsetX = 100f;
  public float spawnOffsetY = 100f; 
  public RectTransform destinationArea;
  public RocketLaunchPadPool rocketLaunchPadPool;

  private float spawnTimer = 0f;
  private float verticalRange;
  private float horizontalRange;

  private RocketsSpawnerManager rocketsSpawnerManager;
  private ShieldComponent playerShieldComponent;


  void Start()
  {
    rocketsSpawnerManager = RocketsSpawnerManager.Instance;

    rocketLaunchPadPool = EnemeyObjectPool.Instance.rocketLaunchPadPool;

    verticalRange =  destinationArea.rect.height / 2;
    horizontalRange = destinationArea.rect.width / 2;
  
    if (player.TryGetComponent(out ShieldComponent shieldComponent))
      playerShieldComponent = shieldComponent;
  }

  void Update()
  {
    UpdatePosition();
    UpdateSpawnTimer();
  }
  
  private bool AllowHomingRocket()
  {
    if (player == null) return false;
    if (playerShieldComponent == null || playerShieldComponent.shield <= 0) return false;

    float chance = Random.value;
    if (chance < rocketsSpawnerManager.homingChance) return true;

    return false;
  }

  private void UpdatePosition()
  {
    transform.position = player.transform.position;
  }

  private void UpdateSpawnTimer()
  {
    if (!isSpawning) return;

    spawnTimer += Time.deltaTime;

    if (spawnTimer > spawnInterval)
    {
      Vector2[] pos = ChooseDestination();

      Vector2 spawnPos = pos[0];
      Vector2 des = pos[1];
      
      if (des != null && spawnPos != null)
      {
        RocketLaunchPad go = (RocketLaunchPad)rocketLaunchPadPool.pool.Get();

        go.homing = AllowHomingRocket();
        go.Init();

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
}
