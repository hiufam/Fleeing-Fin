using System;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(AudioClip))]
public class Sound : MonoBehaviour
{
  private AudioClip audioClip;  
  private Dictionary<AudioClip, int> soundCounts;
  
  private void Awake()
  {
  }

  private void Start()
  {
    soundCounts = SoundFXManager.instance.soundCounts;
  }

  public void Init(AudioClip audioClip)
  {
    this.audioClip = audioClip;
  }

  // public void Init()
  // {
  //   if (soundCounts.TryGetValue(audioClip, out int count))
  //     soundCounts[audioClip] = count + 1;
  //   else
  //     soundCounts.Add(audioClip, 0);
  // }

  private void OnDestroy()
  {
    if (soundCounts.TryGetValue(audioClip, out int count))
      soundCounts[audioClip] = Math.Max(0, count - 1);
  }
}
