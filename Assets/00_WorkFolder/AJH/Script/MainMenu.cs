using System;
using System.Collections;
using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    public static MainMenu Instance { get; private set; }

    public GameObject FadePannel;
    public float fadeOutSeconds = 0.25f;
    public float fadeInSeconds = 0.25f;

    private Image fadeImage;
    public bool IsFading;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        fadeImage = FadePannel.GetComponent<Image>();

        Canvas canvas = GetComponent<Canvas>();
        if (canvas != null)
        {
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 999;
        }

        DontDestroyOnLoad(gameObject);
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    private void Start()
    {
        StartCoroutine(FadeIn());
    }

    public void OnStart()
    {
        // StartCoroutine(FadeLoad(0));
    }

    void OnEnable()
    {
        SceneManager.sceneUnloaded += OnSceneUnloaded;
    }

    private void OnSceneUnloaded(Scene arg0)
    {
        DOTween.KillAll();
    }

    void OnDisable()
    {
        SceneManager.sceneUnloaded -= OnSceneUnloaded;
    }

    public void Journal()
    {
        StartCoroutine(FadeLoad((int)SceneIndex.Dictionary));
    }

    public void BackToMainMeny()
    {
        StartCoroutine(FadeLoad((int)SceneIndex.MainMenu));
    }

    public void Exit()
    {
        Application.Quit();
    }

    public void FadeLoadScene(int sceneIndex)
    {
        StartCoroutine(FadeLoad(sceneIndex));
    }

    private IEnumerator FadeLoad(int sceneIndex)
    {
        if (IsFading) yield break;
        IsFading = true;

        yield return FadeOut();

        AsyncOperation op = SceneManager.LoadSceneAsync(sceneIndex);
        DOTween.KillAll();
        while (!op.isDone)
            yield return null;


        yield return FadeIn();

        IsFading = false;
    }

    public IEnumerator FadeIn()
    {
        FadePannel.SetActive(true);
        fadeImage.raycastTarget = false;
        SetAlpha(1f);

        yield return WaitForStableFrames();

        yield return Fade(1f, 0f, fadeInSeconds);
        FadePannel.SetActive(false);
    }

    public IEnumerator FadeOut()
    {
        FadePannel.SetActive(true);
        FadePannel.transform.SetAsLastSibling();
        fadeImage.raycastTarget = true;

        yield return Fade(0f, 1f, fadeOutSeconds);
    }

    private IEnumerator Fade(float from, float to, float seconds)
    {
        for (float t = 0f; t < seconds; t += Mathf.Min(Time.unscaledDeltaTime, 0.05f))
        {
            SetAlpha(Mathf.Lerp(from, to, Mathf.SmoothStep(0f, 1f, t / seconds)));
            yield return null;
        }
        SetAlpha(to);
    }

    private static IEnumerator WaitForStableFrames()
    {
        int stable = 0;
        float waited = 0f;
        while (stable < 3 && waited < 0.5f)
        {
            yield return null;
            waited += Time.unscaledDeltaTime;
            stable = Time.unscaledDeltaTime < 1f / 40f ? stable + 1 : 0;
        }
    }

    private void SetAlpha(float a)
    {
        Color c = fadeImage.color;
        c.a = a;
        fadeImage.color = c;
    }

    public void OpenStageSelection()
    {
        throw new NotImplementedException();
    }
}
