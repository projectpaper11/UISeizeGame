using UnityEngine;
using UnityEngine.UI;

public class AudioUIController : MonoBehaviour
{
    public Slider masterSlider;
    public Slider bgmSlider;
    public Slider sfxSlider;

    public Image masterIconImage;
    public Image bgmIconImage;
    public Image sfxIconImage;
    
    public Sprite[] soundSprites = new Sprite[2];

    private float lastMasterVolume = 100f;
    private float lastBgmVolume = 100f;
    private float lastSfxVolume = 100f;

    private void Start()
    {
        masterSlider.SetValueWithoutNotify(100f);
        bgmSlider.SetValueWithoutNotify(100f);
        sfxSlider.SetValueWithoutNotify(100f);

        OnMasterSliderChanged(masterSlider.value);
        OnBGMSliderChanged(bgmSlider.value);
        OnSFXSliderChanged(sfxSlider.value);
    }

    public void OnMasterSliderChanged(float value)
    {
        if (AudioManager.Instance != null) AudioManager.Instance.SetMasterVolume(value);
        else SetMixerVolume("MasterVolume", value);
        UpdateIcon(masterIconImage, value);
    }

    public void OnBGMSliderChanged(float value)
    {
        if (AudioManager.Instance != null) AudioManager.Instance.SetBGMVolume(value);
        else SetMixerVolume("BgmVolume", value);
        UpdateIcon(bgmIconImage, value);
    }

    public void OnSFXSliderChanged(float value)
    {
        if (AudioManager.Instance != null) AudioManager.Instance.SetSFXVolume(value);
        else SetMixerVolume("SfxVolume", value);
        UpdateIcon(sfxIconImage, value);
    }

    private static void SetMixerVolume(string parameter, float value)
    {
        var audio = Seize.Audio.SeizeAudio.Instance;
        if (audio != null && audio.SfxGroup != null)
            audio.SfxGroup.audioMixer.SetFloat(parameter,
                20f * Mathf.Log10(Mathf.Clamp(value / 100f, .0001f, 1f)));
    }

    public void ToggleMasterMute()
    {
        if (masterSlider.value > 0f)
        {
            lastMasterVolume = masterSlider.value;
            masterSlider.value = 0f;
        }
        else
        {
            masterSlider.value = lastMasterVolume > 0f ? lastMasterVolume : 100f;
        }
    }

    public void ToggleBGMMute()
    {
        if (bgmSlider.value > 0f)
        {
            lastBgmVolume = bgmSlider.value;
            bgmSlider.value = 0f;
        }
        else
        {
            bgmSlider.value = lastBgmVolume > 0f ? lastBgmVolume : 100f;
        }
    }

    public void ToggleSFXMute()
    {
        if (sfxSlider.value > 0f)
        {
            lastSfxVolume = sfxSlider.value;
            sfxSlider.value = 0f;
        }
        else
        {
            sfxSlider.value = lastSfxVolume > 0f ? lastSfxVolume : 100f;
        }
    }

    private void UpdateIcon(Image targetImage, float value)
    {
        if (targetImage == null || soundSprites == null || soundSprites.Length < 2)
            return;

        targetImage.sprite = soundSprites[value <= 0f ? 1 : 0];
    }
}
