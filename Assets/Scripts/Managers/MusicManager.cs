using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public struct MusicItem
{
  public string uniqueName;
  public AudioClip music;
}

[RequireComponent(typeof(AudioSource))]
public class MusicManager : MonoBehaviour
{
  public List<MusicItem> musicList;

  private AudioSource musicSource;

  private Coroutine deplayCouroutine;
  private Coroutine fadeCoroutine;

  private void Awake()
  {
    musicSource = GetComponent<AudioSource>();
  }

  public void Stop(
    bool fadeEnable = false, bool fadeIn = false, float fadeDuraion = 2f, float fadeTarget = 0f
  )
  {
    if (musicSource.clip == null) return; 
    
    if (fadeEnable)
      fadeCoroutine = StartCoroutine(Fade(fadeIn, musicSource, fadeDuraion, fadeTarget, () =>
      {
        musicSource.Stop();
      }));
  }

  public void ChangeVolume(
    float volume, 
    bool fadeEnable = false, bool fadeIn = false, float fadeDuraion = 2f
  )
  {
    if (musicSource.clip == null) return; 
    
    if (fadeEnable)
    {  
      if (fadeCoroutine != null) StopCoroutine(fadeCoroutine);
      fadeCoroutine = StartCoroutine(Fade(fadeIn, musicSource, fadeDuraion, volume));
    }
    else
      musicSource.volume = volume;
  }

  public void Play(
    string uniqueName, 
    float delay = 0f, float startVolume = 1f,
    bool fadeEnable = false, bool fadeIn = false, float fadeDuraion = 2f, float targetVolume = 0f
  )
  {
    MusicItem? musicItem = musicList.Find((i) => i.uniqueName == uniqueName);

    if (musicItem == null) return;
    
    // Assign
    musicSource.clip = musicItem.Value.music;

    // WARNING: TO MANY NESTED IFS DO SOMETHING ABOUT THIS
    // Delay
    if (delay != 0)
    {
      Action action = () => {
        PlayMusic(startVolume);
        
        // Fade
        if (fadeEnable)
        {
          if (fadeCoroutine != null) StopCoroutine(fadeCoroutine);
          StartCoroutine(Fade(fadeIn, musicSource, fadeDuraion, targetVolume));
        }
      };

      deplayCouroutine = StartCoroutine(DelayedAction(delay, action));
    } 
    else
    {
      PlayMusic(startVolume);
      
      // Fade
      if (fadeEnable)
      {
        if (fadeCoroutine != null) StopCoroutine(fadeCoroutine); 
        StartCoroutine(Fade(fadeIn, musicSource, fadeDuraion, targetVolume));
      }
    }

  }

  private void PlayMusic(float volume = 1f)
  {
    musicSource.volume = volume;
    musicSource.Play();
  }

  private IEnumerator DelayedAction(float delay = 0.2f, Action action = null)
  {
    if (action == null) yield break;

    yield return new WaitForSeconds(delay);
    
    action?.Invoke();
  }

  // Source: https://www.youtube.com/watch?v=kYGXGDjL5jM
  private IEnumerator Fade(bool fadeIn, AudioSource audioSource, float duration, float targetVolume, Action onFaded = null)
  {
    if (audioSource == null) yield break;

    if (!fadeIn)
    {
      double sourceLength = (double)audioSource.clip.samples / audioSource.clip.frequency;
      yield return new WaitForSecondsRealtime((float)(sourceLength - duration));
    }

    float elapsedTime = 0f;
    float startVol = audioSource.volume;

    while (elapsedTime < duration)
    {
      elapsedTime += Time.deltaTime;
      audioSource.volume = Mathf.Lerp(startVol, targetVolume, elapsedTime / duration);

      yield return null;
    }

    onFaded?.Invoke();

    yield break;
  }
}

