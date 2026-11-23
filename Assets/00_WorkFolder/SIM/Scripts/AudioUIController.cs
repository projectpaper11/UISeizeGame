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

    void Start()
    {
        masterSlider.value = 100f;
        bgmSlider.value = 100f;
        sfxSlider.value = 100f;

        AudioManager.Instance.SetMasterVolume(100f);
        AudioManager.Instance.SetBGMVolume(100f);
        AudioManager.Instance.SetSFXVolume(100f);

        UpdateIcon(masterIconImage, masterSlider.value);
        UpdateIcon(bgmIconImage, bgmSlider.value);
        UpdateIcon(sfxIconImage, sfxSlider.value);
    }

    public void OnMasterSliderChanged(float value)
    {
        AudioManager.Instance.SetMasterVolume(value);
        UpdateIcon(masterIconImage, value);
    }

    public void OnBGMSliderChanged(float value)
    {
        AudioManager.Instance.SetBGMVolume(value);
        UpdateIcon(bgmIconImage, value);
    }

    public void OnSFXSliderChanged(float value)
    {
        AudioManager.Instance.SetSFXVolume(value);
        UpdateIcon(sfxIconImage, value);
    }

    private void UpdateIcon(Image targetImage, float value)
    {
        if (targetImage == null || soundSprites == null || soundSprites.Length < 2) return;

        int index = (value <= 0f) ? 1 : 0;
        targetImage.sprite = soundSprites[index];
    }

}
