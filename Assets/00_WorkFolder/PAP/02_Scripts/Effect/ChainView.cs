using DG.Tweening;
using MoreMountains.Feedbacks;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.Effect
{
    public class ChainView : MonoBehaviour
    {
        [SerializeField] private RectTransform chain;
        [SerializeField] private MMF_Player effectPrefab;
        [SerializeField] private CanvasGroup chainGroup;
        
        public CanvasGroup Group => chainGroup;
        
        private Tween _shakeTween;
        private bool isOpened = false;
        public void Initialize(Vector3 position, bool isRight)
        {
            transform.position = position;
            chain.anchoredPosition = new Vector2(isRight ? 100 : -100, 0);
            chain.eulerAngles = new Vector3(0, 0, isRight ? 0 : 180);
            isOpened = false;
        }
        
        public void DisableChain()
        {
            chainGroup.alpha = 0;
        }
        
        public void Open()
        {
            isOpened = true;
            chain.DOAnchorPosX(0, 0.3f).SetEase(Ease.OutBack);
        }
        
        public Tween CloseLeft()
        {
            isOpened = false;
            return chain.DOAnchorPosX(-100, 0.3f).SetEase(Ease.InSine);
        }

        public Tween CloseRight()
        {
            isOpened = false;
            return chain.DOAnchorPosX(100, 0.3f).SetEase(Ease.InSine);
        }

        // 스킬을 부술 때 사슬도 같이 Destroy 되는데, 닫힘/열림/흔들림 트윈이 남아 있으면 missing target 경고가 뜬다
        private void OnDestroy()
        {
            _shakeTween?.Kill();
            chain.DOKill();
        }

        public void BrokenChain()
        {
            MMF_Player effect = Instantiate(effectPrefab, transform.position, transform.rotation);
            effect.PlayFeedbacks();
        }

        public void Shake()
        {
            // 이미 흔들고 있으면 트윈을 또 만들지 않는다 (쌓이면 StopShake로 못 멈춤)
            if (_shakeTween != null && _shakeTween.IsActive()) return;
            _shakeTween = chain.DOShakeAnchorPos(1f,2f, 30, 90f, false,false).SetLoops(-1, LoopType.Restart);
        }

        public void StopShake()
        {
            // 닫힌 상태여도 흔들림은 반드시 멈춘다
            _shakeTween?.Kill();
            _shakeTween = null;
            if (!isOpened) return;
            chain.DOAnchorPos(new Vector2(0,0), 0.1f);
        }
    }
}