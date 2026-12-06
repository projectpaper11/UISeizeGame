using _00_WorkFolder.SIM.Scripts.Setting;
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

    private const string MasterKey = "Volume_Master";
    private const string BgmKey = "Volume_Bgm";
    private const string SfxKey = "Volume_Sfx";
    private const float DefaultVolume = 100f;

    private void Start()
    {
        // 저장해 둔 볼륨을 불러온다 (처음이면 100)
        masterSlider.SetValueWithoutNotify(PlayerPrefs.GetFloat(MasterKey, DefaultVolume));
        bgmSlider.SetValueWithoutNotify(PlayerPrefs.GetFloat(BgmKey, DefaultVolume));
        sfxSlider.SetValueWithoutNotify(PlayerPrefs.GetFloat(SfxKey, DefaultVolume));

        OnMasterSliderChanged(masterSlider.value);
        OnBGMSliderChanged(bgmSlider.value);
        OnSFXSliderChanged(sfxSlider.value);
    }

    public void OnMasterSliderChanged(float value)
    {
        AudioManager.Instance.SetMasterVolume(value);
        UpdateIcon(masterIconImage, value);
        PlayerPrefs.SetFloat(MasterKey, value);
    }

    public void OnBGMSliderChanged(float value)
    {
        AudioManager.Instance.SetBGMVolume(value);
        UpdateIcon(bgmIconImage, value);
        PlayerPrefs.SetFloat(BgmKey, value);
    }

    public void OnSFXSliderChanged(float value)
    {
        AudioManager.Instance.SetSFXVolume(value);
        UpdateIcon(sfxIconImage, value);
        PlayerPrefs.SetFloat(SfxKey, value);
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