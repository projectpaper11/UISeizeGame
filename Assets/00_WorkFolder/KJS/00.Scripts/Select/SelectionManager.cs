using System;
using System.Collections.Generic;
using System.Linq;
using _00_WorkFolder.PAP._02_Scripts.SO;
using _00.Scripts.Select;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class SelectionManager : MonoBehaviour
{
    [Header("Objects")]
    [SerializeField] private List<FrameSelection> _rects;

    [Header("프레임 내려오기")]
    [SerializeField] private float startDelay = 0.3f;     // 씬이 열리고 첫 프레임이 내려오기까지
    [SerializeField] private float dropInterval = 0.8f;   // 프레임끼리 내려오는 간격
    
    [Header("Datas")]
    [SerializeField] private CurrentGameDataSO currentGameDataSO;
    [SerializeField] private LevelUnitListData levelUnitData;
    
    private Queue<FrameSelection> _randomQueue;
    private int index;
    private UnitDataSO[] currentUnits;
    
    private void Start()
    {
        _randomQueue = new Queue<FrameSelection>();
        index = Random.Range(0, _rects.Count);
        
        foreach (var frame in _rects)
        {
            frame.OnClicked += ActiveFalse;
            frame.OnSelected += HandleSelect;
        }
        
        _randomQueue.Enqueue(_rects[index]);
        var item = _rects[index];
        _rects.RemoveAt(index);
        
        foreach (FrameSelection frame in _rects)
        {
            _randomQueue.Enqueue(frame);
        }

        _rects.Add(item);
        ShowFrames().Forget();
        
        currentUnits = new UnitDataSO[_rects.Count];

        for (int i = 0; i < _rects.Count; i++)
        {
            List<UnitDataSO> targetUnits = new List<UnitDataSO>();
            switch (currentGameDataSO.CurrentLevel)
            {
                case 1:
                    targetUnits = levelUnitData.level1Units.ToList();
                    break;
                case 2:
                    targetUnits = levelUnitData.level2Units.ToList();
                    break;
                case 3:
                    targetUnits = levelUnitData.level3Units.ToList();
                    break;
                case 4:
                    targetUnits = levelUnitData.level4Units.ToList();
                    break;
            }

            while (true)
            {
                UnitDataSO targetUnit = targetUnits[Random.Range(0, targetUnits.Count)];
                if (!TargetUnitCanIn(targetUnit))
                {
                    currentUnits[i] = targetUnit;
                    break;
                }
            }
            
            _rects[i].MakeProfileAndInitialize(currentUnits[i]);
        }
    }

    private void HandleSelect(UnitDataSO obj)
    {
        currentGameDataSO.TargetUnitList.Clear();
        currentGameDataSO.TargetUnitList.Add(obj);
    }

    private bool TargetUnitCanIn(UnitDataSO unit)
    {
        return currentUnits.Contains(unit);
    }

    // 씬이 막 열린 첫 프레임들은 로딩 때문에 시간이 크게 튀어서, 실제 시간 기준(Task.Delay)으로 기다리면
    // 앞의 프레임들이 붙어서 내려왔다. 몇 프레임 쉰 뒤 게임 시간 기준 시퀀스로 같은 간격을 맞춘다
    private async UniTaskVoid ShowFrames()
    {
        await UniTask.DelayFrame(2, cancellationToken: this.GetCancellationTokenOnDestroy());

        Sequence seq = DOTween.Sequence().SetLink(gameObject);
        int i = 0;
        while (_randomQueue.Count > 0)
        {
            FrameSelection frame = _randomQueue.Dequeue();
            seq.InsertCallback(startDelay + dropInterval * i++, frame.ShowDownFrame).ToUniTask().Forget();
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