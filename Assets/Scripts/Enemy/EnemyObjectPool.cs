using UnityEngine;

public class EnemeyObjectPool : MonoBehaviour
{
  [SerializeField] private RocketLaunchPad launchPadPrefab;
  [SerializeField] private Rocket rocketPrefab;

  public RocketLaunchPadPool rocketLaunchPadPool;
  public RocketPool rocketPool;

  private static EnemeyObjectPool instance;
  
  public static EnemeyObjectPool Instance
  {
    get
    {
      if (instance == null)
      {
        instance = FindAnyObjectByType<EnemeyObjectPool>();

        if (instance == null)
        {
          GameObject go = new GameObject(typeof(EnemeyObjectPool).Name);
          instance = go.AddComponent<EnemeyObjectPool>();
        }
      }
      return instance;
    }
  }

  void Awake()
  {
    rocketLaunchPadPool = new(launchPadPrefab);
    rocketPool = new(rocketPrefab);
  }
}
