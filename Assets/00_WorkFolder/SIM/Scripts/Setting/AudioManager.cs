using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;
    public AudioMixer masterMixer;
    
    public AudioSource bgm;
    public AudioSource sfx;
    
    public AudioClip[] bgmSounds;
    public AudioClip[] sfxSounds;
    
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
                Destroy(gameObject);
        }
    }
    
    public void SetMasterVolume(float volume)
    { 
            masterMixer.SetFloat("MasterVolume", Mathf.Log10(volume / 100f) * 20f); 
    }
        
    public void SetBGMVolume(float volume) 
    { 
        masterMixer.SetFloat("BgmVolume", Mathf.Log10(volume / 100f) * 20f); 
    }
        
    public void SetSFXVolume(float volume) 
    { 
        masterMixer.SetFloat("SfxVolume", Mathf.Log10(volume / 100f) * 20f); 
    }
    
    public void PlayBGM(int sounds)
    {
        bgm.clip = bgmSounds[sounds];
        bgm.Play();
    }
    
    public void PlaySFX(int sounds)
    { 
        sfx.PlayOneShot(sfxSounds[sounds]);
    }
}
