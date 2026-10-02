using UnityEngine;
using System.Collections;

public class FPSManager : MonoBehaviour
{

	private int FramesPerSec;
	private float frequency = 1.0f;
	private string fps;

	// Source: https://docs.unity3d.com/ScriptReference/Application-targetFrameRate.html
	void Awake()
	{
		QualitySettings.vSyncCount = 0; 
		
		if (Application.platform != RuntimePlatform.WebGLPlayer)
			Application.targetFrameRate = 300;
	}

	void Start()
	{
		#if UNITY_EDITOR
			StartCoroutine(FPS());
		#endif
	}

	// Source: https://discussions.unity.com/t/how-can-i-display-fps-on-android-device/616865
	private IEnumerator FPS()
	{
		for (; ; )
		{
			// Capture frame-per-second
			int lastFrameCount = Time.frameCount;
			float lastTime = Time.realtimeSinceStartup;
			yield return new WaitForSeconds(frequency);
			float timeSpan = Time.realtimeSinceStartup - lastTime;
			int frameCount = Time.frameCount - lastFrameCount;

			// Display it

			fps = string.Format("FPS: {0}", Mathf.RoundToInt(frameCount / timeSpan));
		}
	}


	void OnGUI()
	{
		GUI.Label(new Rect(Screen.width - 100, 10, 150, 20), fps);
	}
}