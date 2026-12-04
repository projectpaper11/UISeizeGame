using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ResolutionController : MonoBehaviour
{
    public TMP_Text screenModeText;
    public TMP_Text resolutionText;
    public GameObject fullScreenCheck;

    private const string ScreenModeLabel = "전체화면";
    private const float TargetAspect = 16f / 9f;
    private const float AspectTolerance = 0.01f;   // 1366x768처럼 거의 16:9인 해상도도 허용

    private List<Resolution> resolutions = new List<Resolution>();
    private int resIndex = 0;
    private bool isFullScreen;

    // 게임이 켜질 때 16:9가 아니면 모니터에 들어가는 가장 큰 16:9 해상도로 맞춘다
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void ApplyStartupResolution()
    {
        if (Application.isEditor) return;
        if (IsSixteenNine(Screen.width, Screen.height)) return;   // 이미 16:9면(설정에서 고른 값 포함) 그대로 둔다

        List<Resolution> list = BuildSixteenNineList();
        int maxWidth = Display.main.systemWidth;
        int maxHeight = Display.main.systemHeight;
        bool fullScreen = Screen.fullScreen;
        Resolution best = list[0];
        foreach (Resolution res in list)
        {
            // 창 모드는 제목 표시줄이 들어갈 수 있게 모니터 높이보다 작은 것만 고른다
            bool fits = res.width <= maxWidth && (fullScreen ? res.height <= maxHeight : res.height < maxHeight);
            if (fits && res.width * res.height >= best.width * best.height)
                best = res;
        }
        Screen.SetResolution(best.width, best.height, Screen.fullScreenMode);
    }

    private static List<Resolution> BuildSixteenNineList()
    {
        var list = new List<Resolution>();
        foreach (Resolution res in Screen.resolutions)
        {
            if (!IsSixteenNine(res.width, res.height)) continue;
            if (!list.Exists(r => r.width == res.width && r.height == res.height))
            {
                list.Add(res);
            }
        }

        // 모니터가 16:9 해상도를 하나도 알려 주지 않으면 기본 16:9 해상도로 채운다
        if (list.Count == 0)
        {
            list.Add(new Resolution { width = 1280, height = 720 });
            list.Add(new Resolution { width = 1920, height = 1080 });
        }
        return list;
    }

    private void Start()
    {
        resolutions = BuildSixteenNineList();

        // 지금 해상도가 목록에 없으면 가장 큰 16:9 해상도를 보여 준다
        resIndex = resolutions.Count - 1;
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

    private static bool IsSixteenNine(int width, int height) =>
        height > 0 && Mathf.Abs((float)width / height - TargetAspect) < AspectTolerance;

}
