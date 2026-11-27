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

        public async UniTask InteractSkill()
        {
            if (!_canInteract) return;
            if (TurnManager.Instance.CurrentTeam == Team.Enemy) return;
            if(mainUnit.IsStunt) return;
            if (SelectController.Instance.IsEquipSkill()) return;
            if (!gameData.currentChainCount.Contains(2) && !gameData.currentChainCount.Contains(1)) return;
            _canInteract = false;
            CurrentEnable = !CurrentEnable;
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
            InteractSkill().Forget();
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
                trm.DOSizeDelta(new Vector2(trm.sizeDelta.x, length), Random.Range(0.1f,0.2f))
                    .SetEase(Ease.OutCubic).OnComplete(() =>
                    {
                        PlaySparkle(toWorld);
                        if (firstHook) PlayHookImpact(toWorld, toTrm, chainCount);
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

            PlayGainImpact(fromDrag);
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
            int cap = balance ? balance.damageStealPermanentCapPerBattle : 2;

            int stolen = target.Damage > 0 ? Mathf.Clamp(Mathf.RoundToInt(target.Damage * rate), 1, target.Damage) : 0;
            target.DamageSeized = true;

            target.Damage -= stolen;
            unit.Damage += stolen;

            int permanent = Mathf.Min(stolen, Mathf.Max(0, cap - _permanentDamageGained));
            unit.Data.damage += permanent;
            _permanentDamageGained += permanent;

            SequenceManager.Instance.UnitViews[target].DrawDamage(target.Damage);
        }

        private void HealthSeize(Unit.Unit unit, Unit.Unit target)
        {
            BalanceDataSO balance = Balance;
            float rate = balance ? balance.healthStealRate : 0.2f;
            float permanentRate = balance ? balance.healthStealPermanentRate : 0.5f;
            int cap = balance ? balance.healthStealPermanentCapPerBattle : 12;

            int stolen = Mathf.Clamp(Mathf.RoundToInt(target.MaxHealth * rate), 1, Mathf.Max(1, target.Health));
            target.HealthSeized = true;

            EffectContext ctx = new();

            target.MaxHealth = Mathf.Max(1, target.MaxHealth - stolen);
            int targetHealth = target.TakeDamage(stolen, ctx, bypassShield: true);

            unit.MaxHealth += stolen;
            unit.TakeHeal(stolen, ctx);

            int permanent = Mathf.Min(Mathf.RoundToInt(stolen * permanentRate), Mathf.Max(0, cap - _permanentHealthGained));
            unit.Data.health += permanent;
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
            for (int i = 0; i < chainCount; i++)
                Punch(chainTransforms[i], new Vector3(0.6f, 0f, 0f), 0.3f);
        }

        private void PlayGainImpact(bool fromDrag)
        {
            Unit.UnitView view = SequenceManager.Instance.UnitViews[mainUnit];
            PlaySparkle(fromDrag ? DragAnchorWorld() : view.transform.position);
            view.SeizeGain();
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

        #region DragSeize
        public void BeginDragSeize(Transform anchor, PointerEventData eventData)
        {
            if (SeizeMotion || _dragging) return;

            _enabledByDrag = false;
            if (!CurrentEnable)
            {
                if (!EnableForDrag()) return;
                _enabledByDrag = true;
            }

            Vector3 pressWorld = eventData.pointerPressRaycast.worldPosition;
            if (pressWorld == Vector3.zero) pressWorld = anchor.position;
            _dragAnchor = anchor;
            _dragAnchorLocal = anchor.InverseTransformPoint(pressWorld);
            _dragging = true;
            DrawDragChain(eventData.position);
        }

        public void DragSeize(PointerEventData eventData)
        {
            if (_dragging) DrawDragChain(eventData.position);
        }

        public void EndDragSeize(PointerEventData eventData)
        {
            if (!_dragging) return;
            _dragging = false;
            DropAsync(FindDropTarget(eventData)).Forget();
        }

        private bool EnableForDrag()
        {
            if (!_canInteract) return false;
            if (TurnManager.Instance.CurrentTeam == Team.Enemy) return false;
            if (mainUnit.IsStunt) return false;
            if (SelectController.Instance.IsEquipSkill()) return false;
            CurrentEnable = true;
            SequenceManager.Instance.UnitViews[mainUnit].ChangeCharacter(1);
            startPlayer.PlayFeedbacks();
            return true;
        }

        private async UniTaskVoid DropAsync(IMonoSeize target)
        {
            if (target == null)
            {
                CancelDrag();
                return;
            }

            if (!_canInteract) await UniTask.WaitUntil(() => _canInteract);

            if (CurrentEnable)
            {
                _fromDrag = true;
                target.SelectSeize();
            }

            if (CurrentEnable) CancelDrag();
        }

        private void CancelDrag()
        {
            _fromDrag = false;
            StopAllHover();
            HideDragChain();
            if (_enabledByDrag && CurrentEnable) InteractSkill().Forget();
        }

        private IMonoSeize FindDropTarget(PointerEventData eventData)
        {
            DropResults.Clear();
            EventSystem.current.RaycastAll(eventData, DropResults);
            foreach (RaycastResult result in DropResults)
            {
                IMonoSeize seize = result.gameObject.GetComponentInParent<IMonoSeize>();
                if (seize is ISeizeHighlightTarget t && t.CanSeizeNow()) return seize;
            }
            return null;
        }

        private Vector3 DragAnchorWorld() => _dragAnchor.TransformPoint(_dragAnchorLocal);

        private void DrawDragChain(Vector2 screenPos)
        {
            RectTransform trm = chainTransforms[0];
            RectTransform parent = (RectTransform)trm.parent;
            Canvas canvas = trm.GetComponentInParent<Canvas>().rootCanvas;
            Camera cam = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(parent, screenPos, cam, out Vector2 to)) return;

            Vector2 from = parent.InverseTransformPoint(DragAnchorWorld());
            Vector2 dir = to - from;

            trm.DOKill();
            trm.localPosition = from;
            trm.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 90f);
            trm.sizeDelta = new Vector2(trm.sizeDelta.x, dir.magnitude);
        }

        private void HideDragChain()
        {
            RectTransform trm = chainTransforms[0];
            trm.DOKill();
            trm.DOSizeDelta(new Vector2(trm.sizeDelta.x, 0f), 0.25f).SetEase(Ease.OutCubic);
        }
        #endregion

        public bool CanSeizePassive(PassiveInstance passive)
        {
            if (passive?._unit == null || passive._unit.CurrentTeam == Team.Player) return false;
            return !mainUnit.PassiveInstances.Contains(passive);
        }
    }
}
