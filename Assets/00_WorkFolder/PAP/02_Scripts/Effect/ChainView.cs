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
            chain.eulerAngles = new Vector3(0,0,isRight ? 0 : 180);
            isOpened = false;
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
            if (_shakeTween != null && _shakeTween.IsActive()) return;
            _shakeTween = chain.DOShakeAnchorPos(1f,2f, 30, 90f, false,false).SetLoops(-1, LoopType.Restart);
        }

        public void StopShake()
        {
            _shakeTween?.Kill();
            _shakeTween = null;
            if (!isOpened) return;
            chain.DOAnchorPos(new Vector2(0,0), 0.1f);
        }
    }
}