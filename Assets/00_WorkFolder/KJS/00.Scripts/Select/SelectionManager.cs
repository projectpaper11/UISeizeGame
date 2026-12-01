using System;
using System.Collections.Generic;
using System.Linq;
using _00_WorkFolder.PAP._02_Scripts.SO;
using _00.Scripts.Select;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using Random = UnityEngine.Random;
using _00_WorkFolder.PAP._02_Scripts.StatusEffects.SO;
using TMPro;

public class SelectionManager : MonoBehaviour
{
    [Header("Objects")]
    [SerializeField] private List<FrameSelection> _rects;

    [Header("프레임 내려오기")]
    [SerializeField] private float startDelay = 0.3f;
    [SerializeField] private float dropInterval = 0.8f; 
    
    [Header("Datas")]
    [SerializeField] private CurrentGameDataSO currentGameDataSO;
    [SerializeField] private LevelUnitListData levelUnitData;

    [SerializeField] private TextMeshProUGUI repairText;
    
    private Queue<FrameSelection> _randomQueue;
    private int index;
    private LevelUnitDataSO[] currentUnits;
    private void Start()
    {
        if (!currentGameDataSO.HasStartedRun)
            currentGameDataSO.StartRun(0);

        if (currentGameDataSO.IsBossStage)
        {
            repairText.DOColor(new(1, 0.3f, 0.3f, 0f), 0);
            repairText.transform.localScale = new Vector3(0.5f, 0.5f, 1f);
            repairText.DOFade(1f, 0.5f);
            repairText.transform.DOScale(Vector3.one, 0.35f);
        }
        
        if (currentGameDataSO.IsFinalStage)
        {
            repairText.SetText("끝.");
        }

        _randomQueue = new Queue<FrameSelection>();
        index = Random.Range(0, _rects.Count);

        foreach (var frame in _rects)
        {
            frame.OnClicked += ActiveFalse;
            frame.OnSelected += HandleSelect;
        }

        if (currentGameDataSO.IsBossStage)
        {
            SetupBossStage();
            return;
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
        
        currentUnits = new LevelUnitDataSO[_rects.Count];

        for (int i = 0; i < _rects.Count; i++)
        {
            List<LevelUnitDataSO> targetUnits = new List<LevelUnitDataSO>();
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
                LevelUnitDataSO targetUnit = targetUnits[Random.Range(0, targetUnits.Count)];
                if (!TargetUnitCanIn(targetUnit))
                {
                    currentUnits[i] = targetUnit;
                    break;
                }
            }
            
            _rects[i].MakeProfileAndInitialize(currentUnits[i]);
        }
    }

    private void SetupBossStage()
    {
        List<LevelUnitDataSO> pool = currentGameDataSO.CurrentLevel switch
        {
            2 => levelUnitData.level2Boss,
            3 => levelUnitData.level3Boss,
            _ => levelUnitData.level4Units,
        };
        currentUnits = Array.Empty<LevelUnitDataSO>();
        if (pool == null || pool.Count == 0)
        {
            Debug.LogWarning($"레벨 {currentGameDataSO.CurrentLevel} 보스 목록이 비어 있습니다.");
            return;
        }

        FrameSelection frame = _rects.OrderBy(x => x.DropTarget.position.x).ElementAt(_rects.Count / 2);
        frame.MakeProfileAndInitialize(pool[Random.Range(0, pool.Count)]);
        _randomQueue.Enqueue(frame);
        ShowFrames().Forget();
    }

    private void HandleSelect(LevelUnitDataSO obj)
    {
        currentGameDataSO.TargetUnitList.Clear();
        currentGameDataSO.TargetUnitList = obj.units.ToList();
    }

    private bool TargetUnitCanIn(LevelUnitDataSO unit)
    {
        return currentUnits.Contains(unit);
    }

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
