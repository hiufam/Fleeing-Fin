using System;
using System.Collections;
using UnityEngine;

public abstract class Weapon : MonoBehaviour
{
	public Vector2 positionOffset = new(0.7f, 0);
	public bool isUsable = true;
	public float coolDown = 0.5f;
	public float knockbackForce = 200.0f;

	private float nextUseTimeStamp = 0f;

	public void Use(Vector2 direction, int type = 0, GameObject origin = null, Action<bool> onUse = null)
	{
		if (nextUseTimeStamp <= Time.time)
		{
			nextUseTimeStamp = Time.time + coolDown;
      onUse?.Invoke(true);
			OnUse(type, direction, origin);
    }
	}

	public abstract void OnUse(int type, Vector2 direction, GameObject origin);
}
