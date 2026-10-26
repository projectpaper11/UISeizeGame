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

    public void FadeInMoveNextScene(string sceneName)
    {
        shadow.DOFade(1f, 1.5f).OnComplete(()=>
        {
            SceneManager.LoadSceneAsync("BattleScene")!.completed += FadeOut;
        });
    }

    public void FadeOut(AsyncOperation async)
    {
        shadow.gameObject.SetActive(true);
        shadow.DOFade(0f, 0.5f);
    }
    
    
    
}
