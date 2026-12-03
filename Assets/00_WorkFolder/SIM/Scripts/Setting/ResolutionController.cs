using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ResolutionController : MonoBehaviour
{
    public TMP_Text screenModeText;
    public TMP_Text resolutionText;
    public GameObject fullScreenCheck;

    private const string ScreenModeLabel = "전체화면";

    private List<Resolution> resolutions = new List<Resolution>();
    private int resIndex = 0;
    private bool isFullScreen;

    private void Start()
    {
        foreach (Resolution res in Screen.resolutions)
        {
            if (!resolutions.Exists(r => r.width == res.width && r.height == res.height))
            {
                resolutions.Add(res);
            }
        }
        
        for (int i = 0; i < resolutions.Count; i++)
        {
            if (resolutions[i].width == Screen.width && resolutions[i].height == Screen.height)
            {
                resIndex = i;
                break;
            }
        }

        isFullScreen = Screen.fullScreen;
        UpdateUI();
    }
    
    public void NextResolution()
    {
        resIndex++;
        if (resIndex >= resolutions.Count) 
        {
            resIndex = 0;
        }
        ApplyResolutiion();
    }

    public void PrevResolution()
    {
        resIndex--;
        if (resIndex < 0)
        {
            resIndex = resolutions.Count - 1;
        }
        ApplyResolutiion();
    }

    public void ToggleScreenMode()
    {
        isFullScreen = !isFullScreen;
        ApplyResolutiion();
    }
    
    void ApplyResolutiion()
    {
        UpdateUI();
        Screen.SetResolution(resolutions[resIndex].width, resolutions[resIndex].height, isFullScreen);
        
        Debug.Log($"적용된 해상도: {resolutions[resIndex].width} x {resolutions[resIndex].height}, 전체화면: {isFullScreen}");
    }

    void UpdateUI()
    {
        resolutionText.text = resolutions[resIndex].width + " x " + resolutions[resIndex].height;
        screenModeText.text = ScreenModeLabel;
        if (fullScreenCheck != null)
            fullScreenCheck.SetActive(isFullScreen);
    }

}
