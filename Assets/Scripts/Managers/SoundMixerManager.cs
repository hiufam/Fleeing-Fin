using System;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

// Source: https://www.youtube.com/watch?v=DU7cgVsU2rM&t=469s
public class SoundMixerManager : MonoBehaviour
{
  [Header("Objects")]
  [SerializeField] private AudioMixer audioMixer;

  [Header("UI")]
  [SerializeField] private Slider masterSlider;  
  [SerializeField] private Slider soundFXSlider;  
  [SerializeField] private Slider musicSlider;  

  public void SetMasterVolume(float level)
  {
    float value = Mathf.Log10(level) * 20f;

    PlayerPrefs.SetFloat("masterVolume", level);
    audioMixer.SetFloat("masterVolume", value);
  }

  public void SetSoundFXVolume(float level)
  {
    float value = Mathf.Log10(level) * 20f;

    PlayerPrefs.SetFloat("soundFXVolume", level);
    audioMixer.SetFloat("soundFXVolume", value);  
  }

  public void SetMusicVolume(float level)
  {
    float value = Mathf.Log10(level) * 20f;

    PlayerPrefs.SetFloat("musicVolume", level);
    audioMixer.SetFloat("musicVolume", value);  
  }

  public void InitVolumeSet()
  {
    masterSlider.value = GetOrDefaultFloat("masterVolume", 1f);
    soundFXSlider.value = GetOrDefaultFloat("soundFXVolume", 1f);
    musicSlider.value = GetOrDefaultFloat("musicVolume", 1f);
  }

  private float GetOrDefaultFloat(string key, float defaultValue)
  {
    if (PlayerPrefs.HasKey(key))
    {
      float value = PlayerPrefs.GetFloat(key);
      
      Debug.Log(value);
      return value;
    }
    
    Debug.Log("NO KET");
    return defaultValue;
  }
}
