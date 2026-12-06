using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[DisallowMultipleComponent]
public class EndingCredits : MonoBehaviour
{
    [Serializable]
    public class CreditImage
    {
        public Sprite sprite;

        [Tooltip("1080p 기준 이미지 너비")]
        [Min(1f)] public float width = 320f;
    }

    [Header("직접 만든 UI 버튼")]
    public Button skipButton;
    public Button menuButton;

    [Header("메인메뉴")]
    [Tooltip("메인메뉴 씬 이름. 예: Lobby")]
    public string nextSceneName;

    [Header("크레딧 글자")]
    public Font creditFont;
    [Min(1)] public int baseFontSize = 40;

    [TextArea(8, 30)]
    public string credits = "UISeizeGame\n\nCREDITS\n\n\nThanks for playing";

    [Header("크레딧 이미지")]
    [Tooltip("Credits에서 [img=0], [img=1]처럼 한 줄에 단독으로 입력")]
    public CreditImage[] images = new CreditImage[0];

    [Header("스크롤 설정")]
    [Tooltip("1080p 기준 초당 올라가는 픽셀 수")]
    [Min(1f)] public float creditSpeed = 100f;
    [Min(0f)] public float creditsFadeTime = 1f;

    [Header("크레딧 BGM")]
    [Tooltip("크레딧이 올라가기 시작할 때 재생할 오디오 소스. Play On Awake는 꺼 둔다.")]
    public AudioSource creditsMusic;

    [Tooltip("켜면 크레딧이 BGM이 끝날 때쯤 같이 끝나도록 스크롤 속도를 자동으로 맞춘다.")]
    public bool matchMusicLength = true;

    [Tooltip("자동 속도를 쓸 때 이보다 느려지지는 않는다 (1080p 기준 px/s)")]
    [Min(1f)] public float minCreditSpeed = 40f;

    [Tooltip("BGM 마지막 몇 초는 크레딧 없이 남겨 둔다")]
    [Min(0f)] public float musicTailTime = 4f;

    [Tooltip("메인메뉴로 나갈 때 BGM이 줄어드는 시간")]
    [Min(0f)] public float musicFadeOutTime = 1.5f;

    private enum State
    {
        Hidden,
        Scrolling,
        WaitingForMenu,
        Loading
    }

    private const float ReferenceHeight = 1080f;

    private State state;
    private RectTransform screen;
    private RectTransform content;
    private CanvasGroup contentGroup;
    private Font activeFont;
    private Vector2 layoutSize;
    private float totalHeight;
    private float elapsed;
    private float activeSpeed;

    private void Awake()
    {
        // 대사·컷씬 동안에는 BGM이 나오지 않게 한다.
        if (creditsMusic != null)
        {
            creditsMusic.playOnAwake = false;
            creditsMusic.Stop();
        }

        if (skipButton != null)
            skipButton.onClick.AddListener(FinishCredits);

        if (menuButton != null)
            menuButton.onClick.AddListener(ReturnToMenu);

        StopCredits();
    }

    private void OnDisable()
    {
        StopCredits();
    }

    private void OnDestroy()
    {
        if (skipButton != null)
            skipButton.onClick.RemoveListener(FinishCredits);

        if (menuButton != null)
            menuButton.onClick.RemoveListener(ReturnToMenu);

        if (screen != null)
            Destroy(screen.gameObject);
    }

    // EndingCutscene에서 마지막 암전이 끝나면 호출한다.
    public void PlayCredits()
    {
        if (skipButton == null || menuButton == null || skipButton == menuButton)
        {
            Debug.LogError(
                "Ending Credits의 Skip Button과 Menu Button에 서로 다른 버튼을 연결해 줘.",
                this
            );
            return;
        }

        Canvas canvas = menuButton.GetComponentInParent<Canvas>(true);
        if (canvas == null)
        {
            Debug.LogError("Menu Button을 Canvas 아래에 배치해 줘.", this);
            return;
        }

        if (screen == null)
            CreateCreditsScreen(canvas.rootCanvas.transform);

        screen.gameObject.SetActive(true);
        activeFont = creditFont != null
            ? creditFont
            : Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        elapsed = 0f;
        state = State.Scrolling;
        skipButton.gameObject.SetActive(true);
        menuButton.gameObject.SetActive(false);

        Canvas.ForceUpdateCanvases();
        BuildContent();
        activeSpeed = GetScrollSpeed();
        PlayCreditsMusic();
        UpdateScroll();
    }

    private float GetScrollSpeed()
    {
        if (!matchMusicLength || creditsMusic == null || creditsMusic.clip == null)
            return creditSpeed;

        float duration = creditsMusic.clip.length / Mathf.Max(0.01f, Mathf.Abs(creditsMusic.pitch)) - musicTailTime;
        if (duration <= 0f)
            return creditSpeed;

        // 화면 아래에서 시작해 마지막 줄이 화면 위로 사라질 때까지 이동하는 거리.
        return Mathf.Max(minCreditSpeed, (ReferenceHeight + totalHeight) / duration);
    }

    private void PlayCreditsMusic()
    {
        if (creditsMusic == null) return;

        StopAllCoroutines();
        creditsMusic.loop = false;
        creditsMusic.time = 0f;
        creditsMusic.Play();
    }

    public void StopCredits()
    {
        state = State.Hidden;

        if (screen != null)
            screen.gameObject.SetActive(false);

        if (skipButton != null)
            skipButton.gameObject.SetActive(false);

        if (menuButton != null)
            menuButton.gameObject.SetActive(false);
    }

    private void Update()
    {
        if (state != State.Scrolling) return;

        if (screen.rect.size != layoutSize)
            BuildContent();

        elapsed += Time.unscaledDeltaTime;
        UpdateScroll();
    }

    private void FinishCredits()
    {
        if (state != State.Scrolling) return;

        state = State.WaitingForMenu;
        content.gameObject.SetActive(false);
        skipButton.gameObject.SetActive(false);
        menuButton.gameObject.SetActive(true);
    }

    private void ReturnToMenu()
    {
        if (state != State.WaitingForMenu) return;

        string sceneName = nextSceneName?.Trim();

        if (string.IsNullOrEmpty(sceneName) ||
            !Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogWarning(
                $"씬 '{sceneName}'을 불러올 수 없어. Next Scene Name과 Scene List를 확인해 줘.",
                this
            );
            return;
        }

        state = State.Loading;
        StartCoroutine(FadeMusicAndLoad(sceneName));
    }

    private IEnumerator FadeMusicAndLoad(string sceneName)
    {
        if (creditsMusic != null && creditsMusic.isPlaying && musicFadeOutTime > 0f)
        {
            float startVolume = creditsMusic.volume;
            for (float t = 0f; t < musicFadeOutTime; t += Time.unscaledDeltaTime)
            {
                creditsMusic.volume = Mathf.Lerp(startVolume, 0f, t / musicFadeOutTime);
                yield return null;
            }
            creditsMusic.Stop();
        }

        SceneManager.LoadSceneAsync(sceneName);
    }

    private void CreateCreditsScreen(Transform canvas)
    {
        screen = CreateRect("Credits Background", canvas);

        // 검은 배경과 스크롤 내용이 직접 만든 버튼 뒤에 그려지게 한다.
        screen.SetAsFirstSibling();
        screen.anchorMin = Vector2.zero;
        screen.anchorMax = Vector2.one;
        screen.offsetMin = Vector2.zero;
        screen.offsetMax = Vector2.zero;

        Image background = screen.gameObject.AddComponent<Image>();
        background.color = Color.black;
        background.raycastTarget = false;

        content = CreateRect("Scrolling Credits", screen);
        content.anchorMin = new Vector2(0.5f, 0f);
        content.anchorMax = content.anchorMin;
        content.pivot = new Vector2(0.5f, 1f);

        contentGroup = content.gameObject.AddComponent<CanvasGroup>();
        contentGroup.interactable = false;
        contentGroup.blocksRaycasts = false;
    }

    private void BuildContent()
    {
        // 해상도가 달라지거나 다시 재생될 때 기존 내용을 재배치한다.
        for (int i = content.childCount - 1; i >= 0; i--)
        {
            GameObject child = content.GetChild(i).gameObject;
            child.SetActive(false);
            Destroy(child);
        }

        content.gameObject.SetActive(true);
        layoutSize = screen.rect.size;

        float scale = Mathf.Max(0.001f, layoutSize.y / ReferenceHeight);
        float width = layoutSize.x * 0.9f / scale;

        content.localScale = Vector3.one * scale;
        totalHeight = 0f;

        string[] lines = (credits ?? "")
            .Replace("\r\n", "\n")
            .Replace('\r', '\n')
            .Split('\n');

        var textLines = new List<string>();

        foreach (string line in lines)
        {
            if (TryReadImageIndex(line, out int index))
            {
                AddTextBlock(textLines, width);
                AddImageBlock(index, width);
            }
            else
            {
                textLines.Add(line);
            }
        }

        AddTextBlock(textLines, width);
        content.sizeDelta = new Vector2(width, totalHeight);
    }

    private void AddTextBlock(List<string> lines, float width)
    {
        if (lines.Count == 0) return;

        RectTransform rect = CreateRect("Credit Text", content);
        PositionBlock(rect, width, 0f);

        Text label = rect.gameObject.AddComponent<Text>();
        label.font = activeFont;
        label.fontSize = Mathf.Max(1, baseFontSize);
        label.color = Color.white;
        label.alignment = TextAnchor.UpperCenter;
        label.supportRichText = true;
        label.horizontalOverflow = HorizontalWrapMode.Wrap;
        label.verticalOverflow = VerticalWrapMode.Overflow;
        label.raycastTarget = false;

        // 이미지 앞뒤에 입력한 빈 줄도 간격으로 유지한다.
        for (int i = 0; i < lines.Count; i++)
        {
            if (lines[i].Length == 0)
                lines[i] = " ";
        }

        label.text = string.Join("\n", lines);
        lines.Clear();

        float height = Mathf.Ceil(label.preferredHeight);
        rect.sizeDelta = new Vector2(width, height);
        totalHeight += height;
    }

    private void AddImageBlock(int index, float maxWidth)
    {
        if (images == null || index >= images.Length) return;

        CreditImage entry = images[index];
        if (entry == null || entry.sprite == null) return;

        Rect source = entry.sprite.rect;
        float width = Mathf.Min(entry.width, maxWidth);
        float height = width * source.height / source.width;

        RectTransform rect = CreateRect("Credit Image", content);
        PositionBlock(rect, width, height);

        Image image = rect.gameObject.AddComponent<Image>();
        image.sprite = entry.sprite;
        image.preserveAspect = true;
        image.raycastTarget = false;

        totalHeight += height;
    }

    private void PositionBlock(RectTransform rect, float width, float height)
    {
        rect.anchorMin = new Vector2(0.5f, 1f);
        rect.anchorMax = rect.anchorMin;
        rect.pivot = new Vector2(0.5f, 1f);
        rect.sizeDelta = new Vector2(width, height);
        rect.anchoredPosition = new Vector2(0f, -totalHeight);
    }

    private void UpdateScroll()
    {
        float distance = elapsed * activeSpeed;
        float scale = content.localScale.y;

        content.anchoredPosition = new Vector2(0f, distance * scale);
        contentGroup.alpha = creditsFadeTime > 0f
            ? Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / creditsFadeTime))
            : 1f;

        // 마지막 줄이나 이미지의 아래쪽 끝까지 화면 위로 올라간 순간.
        if (distance >= ReferenceHeight + totalHeight)
            FinishCredits();
    }

    private static RectTransform CreateRect(string objectName, Transform parent)
    {
        var obj = new GameObject(objectName, typeof(RectTransform));
        var rect = (RectTransform)obj.transform;
        rect.SetParent(parent, false);
        return rect;
    }

    private static bool TryReadImageIndex(string line, out int index)
    {
        index = -1;
        string marker = line.Trim();

        if (!marker.StartsWith("[img=", StringComparison.OrdinalIgnoreCase) ||
            !marker.EndsWith("]", StringComparison.Ordinal))
            return false;

        string number = marker.Substring(5, marker.Length - 6);
        return int.TryParse(number, out index) && index >= 0;
    }
}