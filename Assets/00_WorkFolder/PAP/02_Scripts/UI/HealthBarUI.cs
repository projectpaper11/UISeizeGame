using System;
using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.SeizeSystem;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using Random = UnityEngine.Random;

namespace _00_WorkFolder.PAP._02_Scripts.UI
{
    public class HealthBarUI : MonoSeize, IPointerClickHandler
    {
        private MaterialPropertyBlock _mpb;
        private static readonly int _fillAmountHash = Shader.PropertyToID("_FillAmount");
        [SerializeField] private SpriteRenderer healthFill;
        [SerializeField] private SpriteRenderer healthFade;
        [SerializeField] private TextMeshPro healthText;
        [SerializeField] private SpriteRenderer heartSprite;
        [SerializeField] private SpriteRenderer crackHeartSprite;
        private Tween _fillTween;

        protected override void Awake()
        {
            _mpb = new MaterialPropertyBlock();
            _rectTrm = heartSprite.GetComponent<RectTransform>();
            chainCount = 1;
        }

        public void Initialize(Unit.Unit owner)
        {
            _targetUnit = owner;
        }

        private void OnDestroy()
        {
            _fillTween?.Kill();
        }

        public void ChangeFillBar(float value, int health)
        {
            if (_fillTween != null)
                _fillTween.Kill();
            _fillTween = null;
            healthText.SetText(health.ToString());
            healthFade.GetPropertyBlock(_mpb);
            float targetValue = _mpb.GetFloat(_fillAmountHash);
            healthFill.GetPropertyBlock(_mpb);
            _mpb.SetFloat(_fillAmountHash, value);
            healthFill.SetPropertyBlock(_mpb);
            _fillTween = DOTween.To(() => targetValue, x =>
            {
                targetValue = x;
                healthFade.GetPropertyBlock(_mpb);
                _mpb.SetFloat(_fillAmountHash, targetValue);
                healthFade.SetPropertyBlock(_mpb);
            }, value, 0.5f).SetEase(Ease.InSine);
        }

        public override void HoverEffect()
        {
            base.HoverEffect();
            if (_targetUnit.CurrentTeam == Team.Player) return;
            StartHoverShake(transform, () =>
                transform.DOShakePosition(1f,0.025f, 30, 90f, false,false).SetLoops(-1, LoopType.Restart));
        }

        public override void UnHoverEffect()
        {
            base.UnHoverEffect();
            StopHoverShake();
        }


        public void OnPointerClick(PointerEventData eventData)
        {
            SelectSeize();
        }

        public override bool CanSeizeNow() => base.CanSeizeNow() && !_targetUnit.HealthSeized;

        public override void SelectSeize()
        {
            if (_targetUnit.CurrentTeam == Team.Player) return;
            if (SeizeMainManager.Instance.CurrentEnable)
            {
                SeizeMainManager.Instance.FireChainEffect(_rectTrm, chainCount, _seizable, _targetUnit, this, SeizeType.health).Forget();
            }
               
        }

        public override void Connect(Unit.Unit target, Unit.Unit sender)
        {
            heartSprite.DOFade(1f, 0.2f);
        }

        public override void Pull(Unit.Unit target, Unit.Unit sender)
        {
            base.Pull(target, sender);

            
            WaitPull(target).Forget();
        }

        private async UniTaskVoid WaitPull(Unit.Unit unit)
        {
            await UniTask.Delay(Random.Range(300,600));
            heartSprite.DOFade(0f, 0f).ToUniTask().Forget();
            crackHeartSprite.DOFade(1f, 0f).ToUniTask().Forget();
            crackHeartSprite.DOFade(0f,0.6f).SetEase(Ease.OutCubic).ToUniTask().Forget();
            crackHeartSprite.transform.DOScale(new Vector3(1.2f,1.2f,1.2f),0.6f).SetEase(Ease.OutCubic).OnComplete(() =>
            {
                crackHeartSprite.transform.localScale = Vector3.one;
            }).ToUniTask().Forget();
            SequenceManager.Instance.UnitViews[unit].DrawHealth(unit.Health);
            SeizeMainManager.Instance.SeizeMotion = false;
        }
    }
}