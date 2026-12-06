using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using DG.Tweening;
using MoreMountains.Feedbacks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _00_WorkFolder.PAP._02_Scripts.UI
{
    public class TurnPassUI : MonoBehaviour
    {
        [SerializeField] private RectTransform band;
        [SerializeField] private CanvasGroup bandGroup;
        [SerializeField] private Image[] bandLines;
        [SerializeField] private RectTransform stamp;
        [SerializeField] private CanvasGroup stampGroup;
        [SerializeField] private TextMeshProUGUI labelText;
        [SerializeField] private TextMeshProUGUI turnCountText;
        [SerializeField] private TextMeshProUGUI whoText;
        private static readonly Color PlayerColor = new Color(0.925f, 0.902f, 0.855f, 1f);
        private static readonly Color EnemyColor = new Color(0.878f, 0.341f, 0.29f, 1f);
        private const float HoldTime = 0.5f;
        private const float ShakeAmplitude = 0.17f;
        private Sequence _seq;
        internal bool IsAnimating => _seq != null && _seq.IsActive();

        private void Awake()
        {
            band.localScale = new Vector3(0f, 1f, 1f);
            stampGroup.alpha = 0f;
        }

        public void PassTurnCount(int currentTurn, Team team)
        {
            Color tone = team == Team.Enemy ? EnemyColor : PlayerColor;
            turnCountText.SetText(currentTurn.ToString());
            whoText.SetText(team == Team.Enemy ? "적의 차례" : "나의 차례");
            turnCountText.color = tone;
            whoText.color = tone;
            labelText.color = new Color(tone.r, tone.g, tone.b, 0.8f);
            foreach (Image line in bandLines)
                line.color = new Color(tone.r, tone.g, tone.b, 0.55f);

            _seq?.Kill();
            band.localScale = new Vector3(0f, 1f, 1f);
            bandGroup.alpha = 1f;
            stamp.localScale = Vector3.one * 1.7f;
            stamp.localRotation = Quaternion.Euler(0f, 0f, -9f);
            stampGroup.alpha = 0f;

            float outTime = 0.336f + HoldTime;
            _seq = DOTween.Sequence().SetLink(gameObject);
            _seq.Insert(0f, band.DOScaleX(1f, 0.147f).SetEase(Ease.OutQuart));
            _seq.Insert(0.126f, stamp.DOScale(0.94f, 0.147f).SetEase(Ease.InOutSine));
            _seq.Insert(0.126f, stamp.DOLocalRotate(new Vector3(0f, 0f, -3f), 0.147f).SetEase(Ease.InOutSine));
            _seq.Insert(0.126f, stampGroup.DOFade(1f, 0.147f).SetEase(Ease.InOutSine));
            _seq.Insert(0.273f, stamp.DOScale(1f, 0.063f).SetEase(Ease.OutBack));
            _seq.InsertCallback(0.2625f, () =>
                MMCameraShakeEvent.Trigger(0.22f, ShakeAmplitude, 40f, ShakeAmplitude, ShakeAmplitude, 0f));
            _seq.Insert(outTime, band.DOScaleY(0f, 0.21f).SetEase(Ease.InCubic));
            _seq.Insert(outTime, bandGroup.DOFade(0.6f, 0.21f).SetEase(Ease.InCubic));
            _seq.Insert(outTime, stamp.DOScaleY(0.2f, 0.21f).SetEase(Ease.InOutSine));
            _seq.Insert(outTime, stampGroup.DOFade(0f, 0.21f).SetEase(Ease.InOutSine));
        }

        private void OnDestroy()
        {
            _seq?.Kill();
        }
    }
}
