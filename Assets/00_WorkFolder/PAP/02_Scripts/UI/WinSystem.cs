using _00_WorkFolder.KJS._00.Scripts.SeungChun;
using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using DG.Tweening;
using MoreMountains.Feedbacks;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace _00_WorkFolder.PAP._02_Scripts.UI
{
    public class WinSystem : MonoBehaviour
    {
        [SerializeField] private CanvasGroup group;
        [SerializeField] private Image circleGradient;
        [SerializeField] private Image crossImpact;
        [SerializeField] private MMF_Player openFeedback;
        [SerializeField] private MMF_Player shakeFeedback;
        [SerializeField] private Image nextImage;


        private Sequence _seq;
        private bool _canContinue;
        private bool _clearedRun;
        private void Awake()
        {
            group.alpha = 0;
            group.blocksRaycasts = false;
            transform.localScale = Vector3.zero;
            nextImage.color = Color.clear;
        }
        
        public void OpenWinFrame(bool clearedRun)
        {
            _clearedRun = clearedRun;
            crossImpact.DOFade(1f, 0f);
            crossImpact.transform.DOScale(Vector3.zero, 0.1f);
            _seq = DOTween.Sequence();
            _seq.Append(transform.DOScale(new Vector3(1, 0.1f, 1), 0.25f));
            _seq.Join(group.DOFade(1f,0.5f).SetEase(Ease.InExpo));
            _seq.JoinCallback(() => openFeedback.PlayFeedbacks());
            _seq.Append(transform.DOScale(new Vector3(1, 1, 1), 0.5f).SetEase(Ease.InExpo));
            _seq.Join(circleGradient.DOFade(0.2f,0.5f).SetEase(Ease.InExpo));
            _seq.AppendCallback(() => shakeFeedback.PlayFeedbacks());
            _seq.Append(crossImpact.DOFade(0f,0.5f).SetEase(Ease.OutCubic));
            _seq.Join(crossImpact.transform.DOScale(Vector3.one, 0.5f).SetEase(Ease.OutCubic));
            _seq.Join(nextImage.DOColor(Color.white, 0.5f).SetEase(Ease.OutCubic));
            _seq.AppendCallback(() => _canContinue = true);
            _seq.AppendCallback(() =>
            {
                circleGradient.transform.DOScale(new Vector3(1.1f, 1.1f, 1.1f), 1f).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo);
                nextImage.transform.DOMoveY(nextImage.transform.position.y - 0.1f,0.5f).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo);
            });
        }

        private void OnDestroy()
        {
            _seq?.Kill();
            circleGradient.transform.DOKill();
            nextImage.transform.DOKill();
            nextImage.DOKill();
        }

        private void Update()
        {
            if (!_canContinue || Mouse.current?.leftButton.wasPressedThisFrame != true) return;

            _canContinue = false;
            if (_clearedRun)
                SeungChunManager.RecordClear(BattleSetup.Instance.GameData);

            nextImage.transform.DOScale(new Vector3(1.5f, 1.5f, 1.5f), 0.4f).SetEase(Ease.OutCubic);
            nextImage.DOColor(Color.clear, 0.4f).SetEase(Ease.OutCubic);
            int nextScene = (int)(_clearedRun ? SceneIndex.Ascension : SceneIndex.Select);
            if (FadeManager.Instance != null)
                FadeManager.Instance.FadeInMoveNextScene(nextScene);
            else
                SceneManager.LoadSceneAsync(nextScene);
        }
    }
}
