using UnityEngine;
using UnityEngine.Pool;

// Source: https://docs.unity3d.com/6000.5/Documentation/ScriptReference/Pool.ObjectPool_1.html
public class RocketLaunchPadPool
{
  public ObjectPool<RocketLaunchPad> pool;
  private RocketLaunchPad prefab;

  public RocketLaunchPadPool(RocketLaunchPad prefab, int maxSize = 150, int defaultCapacity = 10)
  {
    this.prefab = prefab;

    pool = new ObjectPool<RocketLaunchPad>(
      createFunc: CreateItem,
      actionOnGet: OnGet,
      actionOnRelease: OnRelease,
      actionOnDestroy: OnDestroyItem,
      collectionCheck: true,   // helps catch double-release mistakes
      defaultCapacity: defaultCapacity,
      maxSize: maxSize
    );
  }

  private RocketLaunchPad CreateItem()
  {
    RocketLaunchPad pooledObject = GameObject.Instantiate(prefab, Vector3.zero, Quaternion.identity);

    pooledObject.gameObject.SetActive(false);
    return pooledObject;
  }

  // Called when an item is taken from the pool.
  private void OnGet(RocketLaunchPad pooledObject)
  {
    pooledObject.gameObject.SetActive(true);
  }

  // Called when an item is returned to the pool.
  private void OnRelease(RocketLaunchPad pooledObject)
  {
    pooledObject.gameObject.SetActive(false);
  }

  // Called when the pool decides to destroy an item (e.g., above max size).
  private void OnDestroyItem(RocketLaunchPad pooledObject)
  {
    GameObject.Destroy(pooledObject);
  }
}
