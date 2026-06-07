using System;
using System.Collections;
using UnityEngine;

public class Weapon : MonoBehaviour
{
	public bool isUsable = true;
	public float coolDown = 0.5f;
	public float knockbackForce = 200.0f;

	private float nextUseTimeStamp = 0f;

	public void Use(Action<bool> onUse = null)
	{
		if (nextUseTimeStamp <= Time.time)
		{
			nextUseTimeStamp = Time.time + coolDown;
      onUse?.Invoke(true);
    }
	}
}
