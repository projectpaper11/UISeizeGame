using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.Passive;
using _00_WorkFolder.PAP._02_Scripts.Skill;
using _00_WorkFolder.PAP._02_Scripts.Skill.Select;
using _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects;
using _00_WorkFolder.PAP._02_Scripts.SO;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using MoreMountains.Feedbacks;
using UnityEngine;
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
        [SerializeField] private RectTransform parentTransform;
        [SerializeField] private RectTransform fromTransform;
        [SerializeField] private RectTransform[] chainTransforms;
        [SerializeField] private MMF_Player sparklePrefab;

        [Header("Feedbacks")]
        [SerializeField] private MMF_Player startPlayer;
        [SerializeField] private MMF_Player endPlayer;
        [SerializeField] private MMF_Player effectPlayer;
        
        public bool CurrentEnable { get; private set; }
        private bool _canInteract = true;
        private IMonoSeize _lastSeize;

        public Unit.Unit mainUnit;
        public bool SeizeMotion = false;

        private void Awake()
        {
            Instance = this;

            // 강탈 사슬은 연출용이라 클릭을 받을 필요가 없다. 켜져 있으면 사슬이 지나가는 자리를 막는다
            foreach (RectTransform chain in chainTransforms)
            {
                if (chain.TryGetComponent(out Graphic graphic))
                    graphic.raycastTarget = false;
            }
        }

        public async UniTask InteractSkill()
        {
            if (!_canInteract) return;
            if (TurnManager.Instance.CurrentTeam == Team.Enemy) return;
            if(mainUnit.IsStunt)  return;
            _canInteract = false;
            CurrentEnable = !CurrentEnable;
            if (CurrentEnable)
            {
                SequenceManager.Instance.UnitViews[mainUnit].ChangeCharacter(1);
                await startPlayer.PlayFeedbacksTask().AsUniTask();
            }
            else
            {
                SequenceManager.Instance.UnitViews[mainUnit].ChangeCharacter(0);
                await endPlayer.PlayFeedbacksTask().AsUniTask();
            }
            _canInteract = true;
        }
        
        public void SetLastSeize(IMonoSeize seize) => _lastSeize = seize;

        public async UniTask FireChainEffect(RectTransform toTrm, int chainCount, ISeizable seizable, Unit.Unit target, IMonoSeize seize, SeizeType seizeType =  SeizeType.normal)
        {
            if (!CurrentEnable) return;
            if (!_canInteract) return;
            if (SeizeMotion) return;
            if (seize.MaxCount() != 0 && mainUnit.SkillInstances.Count >= seize.MaxCount()) return;
            _lastSeize.UnHoverEffect();
            InteractSkill().Forget();
            SelectController.Instance.DisableAll();
            chainCount = Mathf.Min(chainCount, chainTransforms.Length);

            Rect fromRect = fromTransform.rect;
            Rect toRect = toTrm.rect;
            float fromStep = fromRect.width / chainCount;
            float toStep = toRect.width / chainCount;
            
            await UniTask.Delay(Random.Range(150, 300));
            for (int i = 0; i < chainCount; i++)
            {
                RectTransform trm = chainTransforms[i];
                Transform parent = trm.parent;

                Vector3 fromWorld = fromTransform.TransformPoint(
                    new Vector3(fromRect.xMin + fromStep * (i + 0.5f), fromRect.center.y));
                Vector3 toWorld = toTrm.TransformPoint(
                    new Vector3(toRect.xMin + toStep * (i + 0.5f), toRect.center.y));

                Vector2 from = parent.InverseTransformPoint(fromWorld);
                Vector2 to = parent.InverseTransformPoint(toWorld);
                Vector2 dir = to - from;

                trm.localPosition = from;
                
                float degree = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
                trm.localRotation = Quaternion.Euler(0f, 0f, degree - 90f);

                trm.sizeDelta = new Vector2(trm.sizeDelta.x, 0f);
                trm.DOSizeDelta(new Vector2(trm.sizeDelta.x, dir.magnitude), Random.Range(0.1f,0.2f))
                    .SetEase(Ease.OutCubic).OnComplete(() =>
                    {
                        MMF_Player effect = Instantiate(sparklePrefab, toWorld, Quaternion.identity);
                        effect.PlayFeedbacks();
                    }).ToUniTask().Forget();

                await UniTask.Delay(Random.Range(10, 120));
            }
            seize.Connect(mainUnit, target);
            await UniTask.Delay(Random.Range(150, 300));
            SeizeMotion = true;

            switch (seizeType)
            {
                case(SeizeType.normal):
                    Seize(seizable, target);
                    break;
                case(SeizeType.statusEffect):
                    SeizeWithoutOpen(seizable, target);
                    break;
                case(SeizeType.health):
                    HealthSeize(mainUnit, target);
                    break;
                case(SeizeType.cost):
                    break;
                case(SeizeType.damage):
                    DamageSeize(mainUnit, target);
                    break;
            }
            seize.Pull(mainUnit, target);
            while (SeizeMotion)
            {
                for (int i = 0; i < chainCount; i++)
                {
                    RectTransform trm = chainTransforms[i];
                    Transform parent = trm.parent;

                    Vector3 fromWorld = fromTransform.TransformPoint(
                        new Vector3(fromRect.xMin + fromStep * (i + 0.5f), fromRect.center.y));
                    Vector3 toWorld = toTrm.TransformPoint(
                        new Vector3(toRect.xMin + toStep * (i + 0.5f), toRect.center.y));

                    Vector2 from = parent.InverseTransformPoint(fromWorld);
                    Vector2 to = parent.InverseTransformPoint(toWorld);
                    Vector2 dir = to - from;

                    trm.localPosition = from;
                
                    float degree = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
                    trm.localRotation = Quaternion.Euler(0f, 0f, degree - 90f);

                    trm.sizeDelta = new Vector2(trm.sizeDelta.x, dir.magnitude);
                }
                await UniTask.WaitForEndOfFrame();
            }
            
            effectPlayer.PlayFeedbacks();   
            SelectController.Instance.EnableAll();
            for (int i = 0; i < chainCount; i++)
            {
                RectTransform trm = chainTransforms[i];
                trm.DOSizeDelta(new Vector2(trm.sizeDelta.x, 0f), 0.35f).SetEase(Ease.OutCubic).ToUniTask().Forget();
                await UniTask.Delay(Random.Range(30, 60));
            }
        }

        private void DamageSeize(Unit.Unit unit, Unit.Unit target)
        {
            int targetDamage = target.Damage / 3;
            
            target.Damage -= targetDamage;
            
            unit.Damage += targetDamage;
            
            SequenceManager.Instance.UnitViews[target].DrawDamage(target.Damage);
        }

        private void HealthSeize(Unit.Unit unit, Unit.Unit target)
        {
            int targetMaxHealth = target.MaxHealth / 3;
            
            EffectContext ctx = new();
            
            target.MaxHealth -= targetMaxHealth;
            int targetHealth = target.TakeDamage(targetMaxHealth,ctx);
            
            unit.MaxHealth += targetMaxHealth;
            int unitHealth = unit.TakeHeal(targetMaxHealth, ctx);
            
            SequenceManager.Instance.UnitViews[target].DrawHealth(targetHealth);
        }

        private void Seize(ISeizable seizable, Unit.Unit target)
        {
            SelectController.Instance.UnitSelect(mainUnit,SequenceManager.Instance.UnitViews[mainUnit]);
            SelectController.Instance.UnHoverSkillView(CurrentViewType.Info);
            SelectController.Instance.UnHoverSkillView(CurrentViewType.Use);
            seizable.Attach(mainUnit);
            seizable.Detach(target);
        }
        
        private void SeizeWithoutOpen(ISeizable seizable, Unit.Unit target)
        {
            seizable.Attach(mainUnit);
            seizable.Detach(target);
        }

        public bool CanSeizePassive(PassiveInstance passive)
        {
            return !mainUnit.PassiveInstances.Contains(passive);
        }
    }
}