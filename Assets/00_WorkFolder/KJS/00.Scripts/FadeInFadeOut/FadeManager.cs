using System;
using DG.Tweening;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class FadeManager : MonoBehaviour
{
    public static FadeManager Instance;

    [SerializeField] private Image shadow;
    [SerializeField] private GameObject canvas;

    private bool IsBusy;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            DontDestroyOnLoad(canvas);
        }
    }

    private void Start()
    {
        FadeOut(null);
    }

    public void FadeInMoveNextScene(int sceneOrder)
    {
        if (IsBusy) return;
        IsBusy = true;
        shadow.DOFade(1f, 1f).OnComplete(()=>
        {
            DOTween.KillAll();
            SceneManager.LoadSceneAsync(sceneOrder)!.completed += FadeOut;
        });
    }

    public void FadeOut(AsyncOperation async)
    {
        IsBusy = false;
        shadow.gameObject.SetActive(true);
        shadow.DOFade(0f, 0.5f);
    }
    
    
    
}
