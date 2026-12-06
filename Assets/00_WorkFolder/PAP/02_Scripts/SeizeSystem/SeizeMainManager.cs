using System.Collections.Generic;
using System.Linq;
using _00_WorkFolder.KJS._00.Scripts.Dictionary;
using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.Passive;
using _00_WorkFolder.PAP._02_Scripts.Skill;
using _00_WorkFolder.PAP._02_Scripts.Skill.Select;
using _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects;
using _00_WorkFolder.PAP._02_Scripts.SO;
using _00_WorkFolder.PAP._02_Scripts.StatusEffects.SO;
using _00_WorkFolder.PAP._02_Scripts.UI;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using MoreMountains.Feedbacks;
using Seize.Audio;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Random = UnityEngine.Random;

namespace _00_WorkFolder.PAP._02_Scripts.SeizeSystem
{
    public enum SeizeType 
    {
        normal,
        damage,
        cost,
        statusEffect,
        health,
    }
    public class SeizeMainManager : MonoBehaviour
    {
        public static SeizeMainManager Instance;

        [Header("References")]
        [SerializeField] private UnitDataSO data;
        [SerializeField] private CurrentGameDataSO gameData;
        [SerializeField] private RectTransform parentTransform;
        [SerializeField] private RectTransform fromTransform;
        [SerializeField] private RectTransform[] chainTransforms;
        [SerializeField] private MMF_Player sparklePrefab;
        [SerializeField] private SeizeCostVisual[] costVisuals;

        [Header("Feedbacks")]
        [SerializeField] private MMF_Player startPlayer;
        [SerializeField] private MMF_Player endPlayer;
        [SerializeField] private MMF_Player effectPlayer;

        [Header("Seize Impact")]
        [Tooltip("사슬이 대상에 처음 꽂히는 순간 (꽂힌 위치로 재생)")]
        [SerializeField] private MMF_Player hookPlayer;
        [Tooltip("대상을 끌어오기 시작하는 순간 (대상 위치로 재생)")]
        [SerializeField] private MMF_Player pullPlayer;
        private const float MultiChainIntensity = 1.3f;   
        private const float HookTwist = 14f;             
        private const float PullChainJitter = 4f;

        // 파동(ShockwaveEffect): Pause 0.2초 후 링 시작, 링 중심이 강탈 UI(좌측 중앙)에 닿는 시점이 시작 후 약 0.66~0.72초
        private const float DropDelay = 0.66f;
        private const float DropStagger = 0.02f;
        private const float DropShakeDuration = 0.25f;
        private const float DropShakeRatio = 0.012f;
        private const float DropHopRatio = 0.04f;
        private const float DropHopDuration = 0.18f;
        private const float DropFallRatio = 1.2f;
        private const float DropFallDuration = 0.7f;
        private const float DropMaxSpin = 120f;
        private bool _sealed;

        public bool CurrentEnable { get; private set; }
        private bool _canInteract = true;
        private IMonoSeize _lastSeize;

        private static readonly List<RaycastResult> DropResults = new List<RaycastResult>();
        private bool _dragging;
        private bool _enabledByDrag;
        private bool _fromDrag;
        private Transform _dragAnchor;
        private Vector3 _dragAnchorLocal;
        private Rect _toRect;
        private SeizeButton _button;

        public Unit.Unit mainUnit;
        public bool SeizeMotion = false;

        private void Awake()
        {
            Instance = this;

            foreach (RectTransform chain in chainTransforms)
            {
                if (chain.TryGetComponent(out Graphic graphic))
                    graphic.raycastTarget = false;
            }
            ChangeChain();
        }

        private void Start()
        {
            _button = FindFirstObjectByType<SeizeButton>();
            if (BattleSetup.Instance.GameData.IsFinalStage)
            {
                _sealed = true;
                for (int i = 0; i < costVisuals.Length; i++)
                    DropUI(costVisuals[i].transform, DropDelay + DropStagger * i);
                if (_button != null)
                    DropUI(_button.transform, DropDelay + DropStagger * costVisuals.Length);
            }
        }

        private static void DropUI(Transform trm, float delay)
        {
            Canvas canvas = trm.GetComponentInParent<Canvas>();
            RectTransform root = canvas != null ? canvas.rootCanvas.transform as RectTransform : null;
            float height = root != null ? root.rect.height * root.lossyScale.y : Screen.height;
            float startY = trm.position.y;

            DOTween.Sequence().SetLink(trm.gameObject).SetDelay(delay)
                .Append(trm.DOShakePosition(DropShakeDuration, height * DropShakeRatio, 20, 90f, false, true))
                .Append(trm.DOMoveY(startY + height * DropHopRatio, DropHopDuration).SetEase(Ease.OutQuad))
                .Append(trm.DOMoveY(startY - height * DropFallRatio, DropFallDuration).SetEase(Ease.InQuad))
                .Join(trm.DORotate(new Vector3(0f, 0f, Random.Range(-DropMaxSpin, DropMaxSpin)), DropFallDuration,
                    RotateMode.LocalAxisAdd).SetEase(Ease.InQuad))
                .OnComplete(() => trm.gameObject.SetActive(false));
        }

        private void ChangeChain()
        {

            int count = 0;

            foreach (int val in gameData.currentChainCount)
            {
                costVisuals[count].ChangeState(val == 2 ? SeizeCostState.Full : (val == 1 ? SeizeCostState.Half : SeizeCostState.None));
                count++;
            }
        }
        private void Update()
        {
            if (CurrentEnable && !SeizeMotion) SeizeHighlight.Tick();
            else SeizeHighlight.ClearAll();
        }

        // playSound: 사슬을 쏘면서 모드가 꺼질 때는 사슬 소리와 겹치지 않게 끈다
        public async UniTask InteractSkill(bool playSound = true)
        {
            if (!CanInteract()) return;
            _canInteract = false;
            CurrentEnable = !CurrentEnable;
            _button.SeizeChangeMode();
            if (playSound) SeizeAudio.Instance?.PlaySeizeMode(CurrentEnable);
            if (CurrentEnable)
            {
                SequenceManager.Instance.UnitViews[mainUnit].ChangeCharacter(1);
                await startPlayer.PlayFeedbacksTask().AsUniTask();
            }
            else
            {
                StopAllHover();
                SequenceManager.Instance.UnitViews[mainUnit].ChangeCharacter(0);
                await endPlayer.PlayFeedbacksTask().AsUniTask();
            }
            _canInteract = true;
        }

        public bool CanInteract()
        {
            if (_sealed) return false;
            if (!_canInteract) return false;
            if (TurnManager.Instance.CurrentTeam == Team.Enemy) return false;
            if (mainUnit.IsStunt) return false;
            if (SelectController.Instance.IsEquipSkill()) return false;
            if (!gameData.currentChainCount.Contains(2) && !gameData.currentChainCount.Contains(1)) return false;
            return true;
        }

        public void SetLastSeize(IMonoSeize seize) => _lastSeize = seize;

        private void StopAllHover()
        {
            _lastSeize?.UnHoverEffect();
            MonoSeize.StopAllHoverShakes();
            SeizeHighlight.ClearAll();
        }

        public async UniTask FireChainEffect(RectTransform toTrm, int chainCount, ISeizable seizable, Unit.Unit target, IMonoSeize seize, SeizeType seizeType = SeizeType.normal)
        {
            if (!CurrentEnable) return;
            if (!_canInteract) return;
            if (SeizeMotion) return;
            if (seizeType == SeizeType.normal && !gameData.currentChainCount.Contains(2)) {
                NotifyUI.Instance.ShowNotify(NotifyTexts.RandomRollStrings(NotifyTexts.NoBigCostNotify),
                    SequenceManager.Instance.UnitViews[mainUnit].transform.position);
                return; 
                }
            if (seize.MaxCount() != 0 && mainUnit.SkillInstances.Count >= seize.MaxCount())
            {
                NotifyUI.Instance.ShowNotify(NotifyTexts.RandomRollStrings(NotifyTexts.MaxSkillNotify), SequenceManager.Instance.UnitViews[mainUnit].transform.position);
                return;
            }
            if (seize is ISeizeHighlightTarget t && !t.CanSeizeNow()) return;
            bool fromDrag = _fromDrag;
            _fromDrag = false;
            _toRect = seize is MonoSeize mono ? mono.ChainHitRect(toTrm) : toTrm.rect;
            StopAllHover();
            InteractSkill(false).Forget();
            SelectController.Instance.DisableAll();
            chainCount = Mathf.Min(chainCount, chainTransforms.Length);

            int firstFly = 0;
            if (fromDrag)
            {
                RectTransform dragged = chainTransforms[0];
                dragged.DOKill();
                float length = AimChain(0, chainCount, toTrm, true, out Vector3 hitWorld);
                dragged.sizeDelta = new Vector2(dragged.sizeDelta.x, length);
                PlaySparkle(hitWorld);
                PlayHookImpact(hitWorld, toTrm, chainCount);
                SeizeAudio.Instance?.PlaySeizeHook();
                firstFly = 1;
            }

            bool othersFly = firstFly < chainCount;
            if (!fromDrag) await UniTask.Delay(Random.Range(150, 300));
            else if (othersFly) await UniTask.Delay(Random.Range(40, 80));
            for (int i = firstFly; i < chainCount; i++)
            {
                RectTransform trm = chainTransforms[i];
                float length = AimChain(i, chainCount, toTrm, fromDrag, out Vector3 toWorld);
                bool firstHook = !fromDrag && i == firstFly;

                trm.sizeDelta = new Vector2(trm.sizeDelta.x, 0f);
                trm.DOSizeDelta(new Vector2(trm.sizeDelta.x, length), Random.Range(0.1f, 0.2f))
                    .SetEase(Ease.OutCubic).OnComplete(() =>
                    {
                        PlaySparkle(toWorld);
                        // 첫 사슬은 유리 깨지듯 '촹' 한 방, 나머지 사슬은 걸릴 때마다 맑은 '창'
                        if (firstHook)
                        {
                            PlayHookImpact(toWorld, toTrm, chainCount);
                            SeizeAudio.Instance?.PlaySeizeHook();
                        }
                        else SeizeAudio.Instance?.PlaySeizeTing();
                    }).ToUniTask().Forget();

                await UniTask.Delay(fromDrag ? Random.Range(10, 50) : Random.Range(10, 120));
            }
            seize.Connect(mainUnit, target);
            if (!fromDrag) await UniTask.Delay(Random.Range(150, 300));
            else if (othersFly) await UniTask.Delay(200);
            SeizeMotion = true;
            PlayPullImpact(toTrm, chainCount);

            switch (seizeType)
            {
                case (SeizeType.normal):
                    Seize(seizable, target);
                    break;
                case (SeizeType.statusEffect):
                    SeizeWithoutOpen(seizable, target);
                    break;
                case (SeizeType.health):
                    HealthSeize(mainUnit, target);
                    break;
                case (SeizeType.cost):
                    break;
                case (SeizeType.damage):
                    DamageSeize(mainUnit, target);
                    break;
            }

            DiscountSeize(seizeType);
            ChangeChain();
            seize.Pull(mainUnit, target);
            while (SeizeMotion)
            {
                for (int i = 0; i < chainCount; i++)
                {
                    RectTransform trm = chainTransforms[i];
                    float length = AimChain(i, chainCount, toTrm, fromDrag, out _);
                    trm.sizeDelta = new Vector2(trm.sizeDelta.x, length);
                    trm.localPosition += (Vector3)(Random.insideUnitCircle * PullChainJitter);
                }
                await UniTask.WaitForEndOfFrame();
            }

            PlayGainImpact(fromDrag, seizeType);
            effectPlayer.PlayFeedbacks();
            SelectController.Instance.EnableAll();
            for (int i = 0; i < chainCount; i++)
            {
                RectTransform trm = chainTransforms[i];
                trm.DOSizeDelta(new Vector2(trm.sizeDelta.x, 0f), 0.35f).SetEase(Ease.OutCubic).ToUniTask().Forget();
                await UniTask.Delay(Random.Range(30, 60));
            }
        }

        private void DiscountSeize(SeizeType seizeType)
        {
            if (seizeType != SeizeType.normal)
            {
                for (int i = gameData.currentChainCount.Length - 1; i >= 0; --i)
                {
                    if (gameData.currentChainCount[i] != 0)
                    {
                        gameData.currentChainCount[i]--;
                        return;
                    }
                }
            }
            else
            {
                for (int i = gameData.currentChainCount.Length - 1; i >= 0; --i)
                {
                    if (gameData.currentChainCount[i] == 2)
                    {
                        gameData.currentChainCount[i]--;
                        return;
                    }
                }
            }
        }

        private int _permanentHealthGained;
        private int _permanentDamageGained;

        private static BalanceDataSO Balance =>
            BattleSetup.Instance != null && BattleSetup.Instance.GameData != null ? BattleSetup.Instance.GameData.Balance : null;

        private void DamageSeize(Unit.Unit unit, Unit.Unit target)
        {
            BalanceDataSO balance = Balance;
            float rate = balance ? balance.damageStealRate : 0.25f;

            int stolen = target.Damage > 0 ? Mathf.Clamp(Mathf.RoundToInt(target.Damage * rate), 1, target.Damage) : 0;

            target.Damage -= stolen;
            unit.Damage += stolen;

            int permanent = stolen;
            gameData.AddSeizedStats(unit.Data, damage: permanent);
            _permanentDamageGained += permanent;

            SequenceManager.Instance.UnitViews[target].DrawDamage(target.Damage);
        }

        private void HealthSeize(Unit.Unit unit, Unit.Unit target)
        {
            BalanceDataSO balance = Balance;
            float rate = balance ? balance.healthStealRate : 0.2f;
            int cap = int.MaxValue;   // 승천 5는 최대 마나 상한으로 바뀌어 체력 강탈 상한은 없음

            int stolen = Mathf.Clamp(Mathf.RoundToInt(target.MaxHealth * rate), 1, Mathf.Max(1, target.Health));

            EffectContext ctx = new();

            target.MaxHealth = Mathf.Max(1, target.MaxHealth - stolen);
            int targetHealth = target.TakeDamage(stolen, ctx, bypassShield: true);

            unit.MaxHealth += stolen;
            unit.TakeHeal(stolen, ctx);

            int permanent = Mathf.Min(Mathf.RoundToInt(stolen * 1), Mathf.Max(0, cap - _permanentHealthGained));
            gameData.AddSeizedStats(unit.Data, health: permanent);
            _permanentHealthGained += permanent;

            SequenceManager.Instance.UnitViews[target].DrawHealth(targetHealth);
        }

        private void Seize(ISeizable seizable, Unit.Unit target)
        {
            SelectController.Instance.UnitSelect(mainUnit,SequenceManager.Instance.UnitViews[mainUnit]);
            SelectController.Instance.UnHoverSkillView(CurrentViewType.Info);
            SelectController.Instance.UnHoverSkillView(CurrentViewType.Use);
            seizable.Attach(mainUnit);
            seizable.Detach(target);
            RegisterSeizedDiscovery(seizable);
            if (seizable is SkillInstance skill) gameData.RecordAcquiredTags(skill.data.deckTag);
            else if (seizable is PassiveInstance passive) gameData.RecordAcquiredTags(passive.data.deckTag);
        }

        private void RegisterSeizedDiscovery(ISeizable seizable)
        {
            var dictionaryManager = DictionaryManager.Instance;
            if (dictionaryManager == null)
                return;

            switch (seizable)
            {
                case SkillInstance skill:
                    if (skill.data != null && skill._unit.CurrentTeam == Team.Player &&
                        dictionaryManager.skillDictionaryData.TryDiscover(skill.data.skillName))
                        dictionaryManager.Save(dictionaryManager.skillDictionaryData);
                    break;
                case PassiveInstance passive:
                    if (passive.data != null && passive._unit.CurrentTeam == Team.Player &&
                        dictionaryManager.passiveDictionaryData.TryDiscover(passive.data.PassiveName))
                        dictionaryManager.Save(dictionaryManager.passiveDictionaryData);
                    break;
            }
        }

        private void SeizeWithoutOpen(ISeizable seizable, Unit.Unit target)
        {
            seizable.Attach(mainUnit);
            seizable.Detach(target);
        }

        private float AimChain(int i, int chainCount, RectTransform toTrm, bool fromDrag, out Vector3 toWorld)
        {
            RectTransform trm = chainTransforms[i];
            Transform parent = trm.parent;
            Rect fromRect = fromTransform.rect;
            Rect toRect = _toRect;
            float toStep = toRect.width / chainCount;

            Vector2 from;
            if (fromDrag)
            {
                int side = (i + 1) / 2 * (i % 2 == 0 ? -1 : 1);
                from = parent.InverseTransformPoint(DragAnchorWorld());
                toWorld = toTrm.TransformPoint(new Vector3(toRect.center.x + toStep * side, toRect.center.y));
            }
            else
            {
                from = parent.InverseTransformPoint(fromTransform.TransformPoint(fromRect.center));
                toWorld = toTrm.TransformPoint(new Vector3(toRect.xMin + toStep * (i + 0.5f), toRect.center.y));
            }

            Vector2 dir = (Vector2)parent.InverseTransformPoint(toWorld) - from;
            trm.localPosition = from;
            trm.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 90f);
            return dir.magnitude;
        }

        private void PlaySparkle(Vector3 world)
        {
            MMF_Player effect = Instantiate(sparklePrefab, world, Quaternion.identity);
            effect.PlayFeedbacks();
        }

        private static float ImpactIntensity(int chainCount) => chainCount > 1 ? MultiChainIntensity : 1f;

        private void PlayHookImpact(Vector3 world, RectTransform toTrm, int chainCount)
        {
            if (hookPlayer != null) hookPlayer.PlayFeedbacks(world, ImpactIntensity(chainCount));
            Punch(toTrm, Vector3.one * 0.25f, 0.25f);
            Twist(toTrm, HookTwist * (Random.value < 0.5f ? -1f : 1f), 0.35f);
        }

        private void PlayPullImpact(RectTransform toTrm, int chainCount)
        {
            if (pullPlayer != null)
                pullPlayer.PlayFeedbacks(toTrm.TransformPoint(toTrm.rect.center), ImpactIntensity(chainCount));
            SeizeAudio.Instance?.PlaySeizePull();
            for (int i = 0; i < chainCount; i++)
                Punch(chainTransforms[i], new Vector3(0.6f, 0f, 0f), 0.3f);
        }

        private void PlayGainImpact(bool fromDrag, SeizeType seizeType)
        {
            Unit.UnitView view = SequenceManager.Instance.UnitViews[mainUnit];
            PlaySparkle(fromDrag ? DragAnchorWorld() : view.transform.position);
            view.SeizeGain();
            SeizeAudio.Instance?.PlaySeizeGain(seizeType);
        }

        private static void Twist(Transform trm, float angle, float duration)
        {
            Quaternion baseRot = trm.localRotation;
            trm.DOPunchRotation(new Vector3(0f, 0f, angle), duration, 10, 0.6f)
                .SetLink(trm.gameObject)
                .OnKill(() => { if (trm != null) trm.localRotation = baseRot; });
        }

        private static void Punch(Transform trm, Vector3 punch, float duration)
        {
            Vector3 baseScale = trm.localScale;
            trm.DOPunchScale(Vector3.Scale(baseScale, punch), duration, 8, 0.6f)
                .SetLink(trm.gameObject)
                .OnKill(() => { if (trm != null) trm.localScale = baseScale; });
        }
        private Vector3 DragAnchorWorld() => _dragAnchor.TransformPoint(_dragAnchorLocal);

        public bool CanSeizePassive(PassiveInstance passive)
        {
            if (passive?._unit == null || passive._unit.CurrentTeam == Team.Player) return false;
            return !mainUnit.PassiveInstances.Contains(passive);
        }
    }
}
