using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    public GameObject FadePannel;
    public float fadeTime = 0.5f;

    private Image fadeImage;
    private bool isFading;

    private void Awake()
    {
        fadeImage = FadePannel.GetComponent<Image>();
    }

    private void Start()
    {
        StartCoroutine(FadeIn());
    }

    public void OnStart()
    {
        StartCoroutine(FadeLoad(0));
    }

    public void Journal()
    {
        StartCoroutine(FadeLoad(2));
    }

    public void Exit()
    {
        Application.Quit();
    }

    private IEnumerator FadeLoad(int sceneIndex)
    {
        if (isFading) yield break;
        isFading = true;

        yield return FadeOut();
        SceneManager.LoadScene(sceneIndex);
    }

    public IEnumerator FadeIn()
    {
        FadePannel.SetActive(true);
        fadeImage.raycastTarget = false;

        for (float t = 0f; t < fadeTime; t += Time.deltaTime)
        {
            SetAlpha(1f - t / fadeTime);
            yield return null;
        }
        SetAlpha(0f);
        FadePannel.SetActive(false);
    }

    public IEnumerator FadeOut()
    {
        FadePannel.SetActive(true);
        FadePannel.transform.SetAsLastSibling(); 
        fadeImage.raycastTarget = true;

        for (float t = 0f; t < fadeTime; t += Time.deltaTime)
        {
            SetAlpha(t / fadeTime);
            yield return null;
        }
        SetAlpha(1f);
    }

    private void SetAlpha(float a)
    {
        Color c = fadeImage.color;
        c.a = a;
        fadeImage.color = c;
    }
}
