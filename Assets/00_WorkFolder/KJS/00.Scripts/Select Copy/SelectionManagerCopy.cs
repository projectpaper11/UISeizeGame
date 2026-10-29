using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using _00.Scripts.Select;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class SelectionManagerCopy : MonoBehaviour
{
    
    
    [Header("Objects")]
    [SerializeField] private List<FrameSelectionCopy> _rects;

    [SerializeField] private Image shadow;
    
    [Header("Setting")]
    [SerializeField]private float fadeDelay = 2f;
    
    private Queue<FrameSelectionCopy> _randomQueue;
    private int index;
    
    private void Start()
    {
        _randomQueue = new Queue<FrameSelectionCopy>();
        shadow.gameObject.SetActive(true);
        index = Random.Range(0, _rects.Count);
        
        foreach (var frame in _rects)
        {
            frame.OnClicked += ActiveFalse;
        }
        
        _randomQueue.Enqueue(_rects[index]);
        var item = _rects[index];
        _rects.RemoveAt(index);
        
        foreach (var frame in _rects)
        {
            _randomQueue.Enqueue(frame);
        }

        _rects.Add(item);
        FadeOut();
    }

    private void FadeOut()
    {
        shadow.DOFade(0f, fadeDelay).OnComplete(()=>
        {
            ShowFrames();
            shadow.raycastTarget = false;
        });
        
        Debug.Log("fadeout");
    }

    private async void ShowFrames()
    {
        while (_randomQueue.Count > 0)
        {
            _randomQueue.Dequeue().ShowDownFrame();
            await Task.Delay(800);
        }
    }

    private void ActiveFalse()
    {
        foreach (var frame in _rects)
        {
            frame.CanClick = false;
        }
    }

    private void OnDisable()
    {
        foreach (var frame in _rects)
        {
            frame.OnClicked -= ActiveFalse;
        }
    }
}