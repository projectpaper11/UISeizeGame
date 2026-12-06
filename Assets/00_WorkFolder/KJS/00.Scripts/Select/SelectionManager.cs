using System;
using System.Collections.Generic;
using System.Linq;
using _00_WorkFolder.PAP._02_Scripts.SO;
using _00.Scripts.Select;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Seize.Audio;
using UnityEngine;
using Random = UnityEngine.Random;
using _00_WorkFolder.PAP._02_Scripts.StatusEffects.SO;
using TMPro;

public class SelectionManager : MonoBehaviour
{
    private const string BossWarningText = "위협 요소 감지";

    [Header("Objects")]
    [SerializeField] private List<FrameSelection> _rects;

    [Header("프레임 내려오기")]
    [SerializeField] private float startDelay = 0.3f;
    [SerializeField] private float dropInterval = 0.8f; 
    
    [Header("Datas")]
    [SerializeField] private CurrentGameDataSO currentGameDataSO;
    [SerializeField] private LevelUnitListData levelUnitData;

    [SerializeField] private TextMeshProUGUI repairText;
    [SerializeField] private TextMeshProUGUI bossCountText;

    private Queue<FrameSelection> _randomQueue;
    private int index;
    private LevelUnitDataSO[] currentUnits;
    private void Start()
    {
        if (!currentGameDataSO.HasStartedRun)
            currentGameDataSO.StartRun(0);

        ShowBossCount();

        if (currentGameDataSO.IsBossStage)
        {
            repairText.SetText(BossWarningText);
            repairText.DOColor(new(1, 0.3f, 0.3f, 0f), 0);
            repairText.transform.localScale = new Vector3(0.5f, 0.5f, 1f);
            repairText.DOFade(1f, 0.5f);
            repairText.transform.DOScale(Vector3.one, 0.35f);
        }
        
        if (currentGameDataSO.IsFinalStage)
        {
            repairText.SetText("끝.");
        }

        SeizeAudio.Instance?.StartSelectFlow();   // 사슬이 흘러내리는 동안 계속 '스르르륵'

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
        
        List<LevelUnitDataSO> pool = currentGameDataSO.CurrentLevel switch
        {
            1 => levelUnitData.level1Units,
            2 => levelUnitData.level2Units,
            3 => levelUnitData.level3Units,
            _ => levelUnitData.level4Units,
        };
        currentUnits = DeckEncounterSelection.Draw(pool, _rects.Count, currentGameDataSO.GetLeadingDeckTag()).ToArray();
        for (int i = 0; i < _rects.Count; i++)
        {
            _rects[i].gameObject.SetActive(i < currentUnits.Length);
            if (i < currentUnits.Length) _rects[i].MakeProfileAndInitialize(currentUnits[i]);
        }
    }

    // 지금 몇 막인지, 보스까지 전투가 몇 번 남았는지 (이번 전투 포함)
    private void ShowBossCount()
    {
        if (!bossCountText) return;

        int stage = currentGameDataSO.CurrentStage;
        int act = 1;
        for (int i = 0; i < stage; i++)
            if (CurrentGameDataSO.GetStageInfo(i).boss) act++;

        int bossStage = stage;
        while (bossStage < CurrentGameDataSO.StageCount - 1 && !CurrentGameDataSO.GetStageInfo(bossStage).boss)
            bossStage++;

        int left = bossStage - stage;
        if (currentGameDataSO.IsFinalStage)
            bossCountText.SetText($"{act}막  ·  끝");
        else if (left == 0)
            bossCountText.SetText($"{act}막  ·  <color=#F55>고위험</color>");
        else
            bossCountText.SetText($"{act}막  ·  고위험군 진입 <color=#F55>{left}</color> 남음");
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
        if (!isActiveAndEnabled) return;

        Sequence seq = DOTween.Sequence().SetLink(gameObject);
        int i = 0;
        float lastCatch = 0f;
        while (_randomQueue.Count > 0)
        {
            FrameSelection frame = _randomQueue.Dequeue();
            if (!frame.gameObject.activeSelf) continue;
            float at = startDelay + dropInterval * i++;
            seq.InsertCallback(at, frame.ShowDownFrame).ToUniTask().Forget();
            lastCatch = at + frame.CatchTime;
        }

        if (!currentGameDataSO.IsBossStage)
            seq.InsertCallback(lastCatch, () => SeizeAudio.Instance?.StopSelectFlow()).ToUniTask().Forget();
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
