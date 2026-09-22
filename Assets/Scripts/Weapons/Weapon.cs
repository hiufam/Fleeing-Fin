using System;
using System.Collections;
using UnityEngine;
using UnityEngine.AI;


public abstract class Weapon : MonoBehaviour
{
	public int maxUsageCount = 3;
	public Sprite icon;
	public bool isSkill = false;
	public float coolDown = 0.5f;
	public float reloadTime = 3f;

	protected float nextUseTimeStamp = 0f;
	protected int usageCount = 3;
	protected float reloadTimer = 0f;
	protected Transform holder;

	// Reloading percentage from 0 to 1
  public Action<float> onReloading;

	public void SetHolder(Transform holder)
	{
		this.holder = holder;
	}

  public void Use(Vector2 direction, Action<bool> onUse = null)
	{

		if (nextUseTimeStamp <= Time.time && usageCount > 0)
		{
			if (OnUse(direction, holder.gameObject))
			{
				usageCount--;

				nextUseTimeStamp = Time.time + coolDown;
				onUse?.Invoke(true);
			}

    }
	}

	public void Remove()
	{
		OnRemove();
	}


  public void Start()
  {
    usageCount = maxUsageCount;
		OnStart();
  }

  public void Update()
	{
		if (usageCount >= 0 && usageCount < maxUsageCount)
    {
      reloadTimer += Time.deltaTime;

      if (reloadTimer >= reloadTime)
      {
        usageCount++;
        reloadTimer = 0;
      }

      onReloading?.Invoke(reloadTimer / reloadTime);
    }

		OnUpdate();
	}

	public int GetUsageCount()
  {
    return usageCount;
  }

	protected abstract bool OnUse(Vector2 direction, GameObject origin);
	protected abstract void OnRemove();
	protected abstract void OnUpdate();
	protected abstract void OnStart();
}
