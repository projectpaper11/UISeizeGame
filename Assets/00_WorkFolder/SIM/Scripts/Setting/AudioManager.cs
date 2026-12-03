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
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private static float ToDecibels(float volume)
    {
        float normalizedVolume = Mathf.Clamp(volume / 100f, 0.0001f, 1f);
        return 20f * Mathf.Log10(normalizedVolume);
    }

    public void SetMasterVolume(float volume)
    {
        masterMixer.SetFloat("MasterVolume", ToDecibels(volume));
    }

    public void SetBGMVolume(float volume)
    {
        masterMixer.SetFloat("BgmVolume", ToDecibels(volume));
    }

    public void SetSFXVolume(float volume)
    {
        masterMixer.SetFloat("SfxVolume", ToDecibels(volume));
    }

    public void PlayBGM(int sounds)
    {
        bgm.clip = bgmSounds[sounds];
        bgm.Play();
    }

    public void PlaySFX(int sounds)
    {
        if (Seize.Audio.SeizeAudio.Instance) sfx.outputAudioMixerGroup = Seize.Audio.SeizeAudio.Instance.SfxGroup;
        sfx.PlayOneShot(sfxSounds[sounds]);
    }
}
