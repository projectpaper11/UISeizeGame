using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using _00.Scripts.Select;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class SelectionManager : MonoBehaviour
{
    
    
    [Header("Objects")]
    [SerializeField] private List<FrameSelection> _rects;
    
    private Queue<FrameSelection> _randomQueue;
    private int index;
    
    private void Start()
    {
        _randomQueue = new Queue<FrameSelection>();
        index = Random.Range(0, _rects.Count);
        
        foreach (var frame in _rects)
        {
            frame.OnClicked += ActiveFalse;
        }
        
        _randomQueue.Enqueue(_rects[index]);
        var item = _rects[index];
        _rects.RemoveAt(index);
        
        foreach (FrameSelection frame in _rects)
        {
            _randomQueue.Enqueue(frame);
        }

        _rects.Add(item);
        ShowFrames();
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