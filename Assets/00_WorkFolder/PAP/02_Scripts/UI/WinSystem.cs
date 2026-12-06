using _00_WorkFolder.KJS._00.Scripts.SeungChun;
using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.StatusEffects.SO;
using _00_WorkFolder.PAP._02_Scripts.Tutorials;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using MoreMountains.Feedbacks;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace _00_WorkFolder.PAP._02_Scripts.UI
{
    public class WinSystem : MonoBehaviour
    {
        private const int NormalFragmentPerLevel = 5;
        private const int BossFragmentPerLevel = 30;
        private const float BonusRevealDelay = 0.15f;
        private const float BackingAlpha = 1f;
        private const float BackingStartWidth = 0.6f;
        private const float DividerDrawSeconds = 0.45f;
        private const float DividerAlpha = 0.9f;
        private const float BonusTextLag = 0.12f;
        private const float BonusFadeSeconds = 0.3f;
        private const float BonusRiseDistance = 16f;
        private const float BonusCountSeconds = 0.55f;
        private const float BonusPunchScale = 0.08f;
        private const float BonusPunchSeconds = 0.3f;
        private const float ChainLineLag = 0.15f;
        private const float ChainFadeSeconds = 0.5f;
        private const string ChainRestoredLine = "모든 사슬이 복구되었다";

        [SerializeField] private CanvasGroup group;
        [SerializeField] private Image circleGradient;
        [SerializeField] private Image crossImpact;
        [SerializeField] private MMF_Player openFeedback;
        [SerializeField] private MMF_Player shakeFeedback;
        [SerializeField] private Image nextImage;

        [SerializeField] private SceneIndex targetScene = SceneIndex.NULL;
        [SerializeField] private TextMeshProUGUI bonusText;
        [SerializeField] private Image bonusBacking;
        [SerializeField] private Image bonusDivider;
        [SerializeField] private TextMeshProUGUI chainText;
        [SerializeField] private CurrentGameDataSO gameData;
        [SerializeField] private TutorialMain2 tutorial;


        private Sequence _seq;
        private bool _canContinue;
        private bool _clearedRun;
        private string[] _interludeLines; // 보스를 이긴 뒤 다음 화면으로 가기 전에 보여 줄 막간 대사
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
            // 튜토리얼(targetScene 지정)은 파편을 주지 않는다
            bool isRun = targetScene == SceneIndex.NULL;
            int addFragment = !isRun ? 0 : gameData.IsBossStage
                ? BossFragmentPerLevel * (gameData.CurrentLevel - 1)
                : NormalFragmentPerLevel * gameData.CurrentLevel;
            if (addFragment > 0)
            {
                DataManager.TryLoad(out RogueLiteData data);
                data.ChainPoint += addFragment;
                DataManager.TrySave(data);
            }

            // 최종 보스: 승리 창(X 연출) 없이 바로 페이드 후 엔딩씬으로
            if (clearedRun)
            {
                if (FadeManager.Instance != null)
                    FadeManager.Instance.FadeInMoveNextScene((int)SceneIndex.Ending);
                else
                    SceneManager.LoadSceneAsync((int)SceneIndex.Ending);
                return;
            }

            // 스테이지가 넘어가기 전에 몇 번째 보스였는지 확인해 둔다
            _interludeLines = isRun && StoryInterlude.Instance != null ? StoryInterlude.LinesAfterBoss(gameData) : null;

            if (Seize.Audio.SeizeAudio.Instance) Seize.Audio.SeizeAudio.Instance.PlayVictory();
            crossImpact.DOFade(1f, 0f);
            crossImpact.transform.DOScale(Vector3.zero, 0.1f);
            _seq = DOTween.Sequence();
            _seq.Append(transform.DOScale(new Vector3(1, 0.1f, 1), 0.25f));
            _seq.Join(group.DOFade(1f,0.5f).SetEase(Ease.InExpo));
            _seq.JoinCallback(() => openFeedback.PlayFeedbacks());
            _seq.Append(transform.DOScale(new Vector3(1, 1, 1), 0.5f).SetEase(Ease.InExpo));
            _seq.Join(circleGradient.DOFade(0.2f,0.5f).SetEase(Ease.InExpo));
            _seq.AppendCallback(() => shakeFeedback.PlayFeedbacks());
            float landedAt = _seq.Duration(false);
            _seq.Append(crossImpact.DOFade(0f,0.5f).SetEase(Ease.OutCubic));
            _seq.Join(crossImpact.transform.DOScale(Vector3.one, 0.5f).SetEase(Ease.OutCubic));
            _seq.Join(nextImage.DOColor(Color.white, 0.5f).SetEase(Ease.OutCubic));
            // 승리 배너가 내려앉은 뒤에 보상 문구를 따로 띄워 눈에 들어오게 한다
            if (bonusText)
                InsertBonusReveal(landedAt + BonusRevealDelay, addFragment,
                    gameData.IsBossStage && !gameData.IsFinalStage);
            _seq.AppendCallback(() => _canContinue = true);
            _seq.AppendCallback(() =>
            {
                circleGradient.transform.DOScale(new Vector3(1.1f, 1.1f, 1.1f), 1f).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo);
                nextImage.transform.DOMoveY(nextImage.transform.position.y - 0.1f, 0.5f).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo);
            });
            

        }

        // 먹선 띠가 번지고 붉은 선이 그어지고 → 파편 수치가 떠오르며 올라가고 → (보스) 사슬 복구 문구가 천천히 번진다
        private void InsertBonusReveal(float at, int fragment, bool chainRestored)
        {
            if (bonusBacking)
            {
                _seq.Insert(at, bonusBacking.DOFade(BackingAlpha, DividerDrawSeconds));
                _seq.Insert(at, bonusBacking.rectTransform.DOScaleX(1f, DividerDrawSeconds).From(BackingStartWidth).SetEase(Ease.OutCubic));
            }
            if (bonusDivider)
            {
                _seq.Insert(at, bonusDivider.DOFade(DividerAlpha, DividerDrawSeconds));
                _seq.Insert(at, bonusDivider.rectTransform.DOScaleX(1f, DividerDrawSeconds).From(0f).SetEase(Ease.OutCubic));
            }

            float textAt = at + BonusTextLag;
            var textTrm = bonusText.rectTransform;
            float textY = textTrm.anchoredPosition.y;
            bonusText.SetText(FormatBonus(0));
            _seq.Insert(textAt, bonusText.DOFade(1f, BonusFadeSeconds));
            _seq.Insert(textAt, textTrm.DOAnchorPosY(textY, BonusFadeSeconds).From(new Vector2(textTrm.anchoredPosition.x, textY - BonusRiseDistance)).SetEase(Ease.OutCubic));
            _seq.Insert(textAt, DOTween.To(() => 0, value => bonusText.SetText(FormatBonus(value)),
                fragment, BonusCountSeconds).SetEase(Ease.OutCubic));
            float countedAt = textAt + BonusCountSeconds;
            _seq.Insert(countedAt, textTrm.DOPunchScale(Vector3.one * BonusPunchScale, BonusPunchSeconds, 6, 0f));

            if (!chainRestored || !chainText)
                return;
            var chainTrm = chainText.rectTransform;
            float chainY = chainTrm.anchoredPosition.y;
            chainText.SetText(ChainRestoredLine);
            float chainAt = countedAt + ChainLineLag;
            _seq.Insert(chainAt, chainText.DOFade(1f, ChainFadeSeconds).SetEase(Ease.OutSine));
            _seq.Insert(chainAt, chainTrm.DOAnchorPosY(chainY, ChainFadeSeconds).From(new Vector2(chainTrm.anchoredPosition.x, chainY - BonusRiseDistance * 0.5f)).SetEase(Ease.OutCubic));
        }

        private static string FormatBonus(int fragment) =>
            $"<size=55%><color=#D9D9D9><cspace=0.3em>파편</cspace></color></size>  +{fragment}";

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
            ContinueAsync().Forget();
        }

        private async UniTaskVoid ContinueAsync()
        {
            if (tutorial)
                await tutorial.ShowAfterVictory().ToUniTask(cancellationToken: this.GetCancellationTokenOnDestroy());

            if (_interludeLines != null && StoryInterlude.Instance != null)
                await StoryInterlude.Instance.PlayAsync(_interludeLines, holdBlack: true);

            if (_clearedRun)
                SeungChunManager.RecordClear(BattleSetup.Instance.GameData);
            else if(targetScene != SceneIndex.NULL)
            {
                SeungChunManager.TryLoad(out ClearData data);
                if (data.ClearCount == 0)
                data.ClearCount++;
                SeungChunManager.TrySave(data);
            }
            nextImage.transform.DOScale(new Vector3(1.5f, 1.5f, 1.5f), 0.4f).SetEase(Ease.OutCubic).ToUniTask().Forget();
            nextImage.DOColor(Color.clear, 0.4f).SetEase(Ease.OutCubic).ToUniTask().Forget();
            int nextScene = targetScene == SceneIndex.NULL ? (int)(_clearedRun ? SceneIndex.MainMenu : SceneIndex.Select) : (int)targetScene;
            if (FadeManager.Instance != null)
                FadeManager.Instance.FadeInMoveNextScene(nextScene);
            else
                SceneManager.LoadSceneAsync(nextScene).ToUniTask().Forget();
        }
    }
}
