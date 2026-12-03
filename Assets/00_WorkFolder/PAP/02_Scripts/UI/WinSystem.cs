using _00_WorkFolder.KJS._00.Scripts.SeungChun;
using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.StatusEffects.SO;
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

        [SerializeField] private CanvasGroup group;
        [SerializeField] private Image circleGradient;
        [SerializeField] private Image crossImpact;
        [SerializeField] private MMF_Player openFeedback;
        [SerializeField] private MMF_Player shakeFeedback;
        [SerializeField] private Image nextImage;

        [SerializeField] private SceneIndex targetScene = SceneIndex.NULL;
        [SerializeField] private TextMeshProUGUI bonusText;
        [SerializeField] private CurrentGameDataSO gameData;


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

            if (Seize.Audio.SeizeAudio.Instance) Seize.Audio.SeizeAudio.Instance.PlayVictory();
            crossImpact.DOFade(1f, 0f);
            crossImpact.transform.DOScale(Vector3.zero, 0.1f);
            _seq = DOTween.Sequence();
            _seq.Append(transform.DOScale(new Vector3(1, 0.1f, 1), 0.25f));
            if (bonusText)
            {
                bonusText.SetText(gameData.IsBossStage && !gameData.IsFinalStage
                    ? $"<color=#F55>파편 + {addFragment}\n\n모든 사슬이 복구 되었다."
                    : $"<color=#F55>파편 + {addFragment}");
                _seq.Join(bonusText.DOFade(1f, 0.25f));
            }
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
                nextImage.transform.DOMoveY(nextImage.transform.position.y - 0.1f, 0.5f).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo);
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
            else if(targetScene != SceneIndex.NULL)
            {
                SeungChunManager.TryLoad(out ClearData data);
                if (data.ClearCount == 0)
                data.ClearCount++;
                SeungChunManager.TrySave(data);
            }
            nextImage.transform.DOScale(new Vector3(1.5f, 1.5f, 1.5f), 0.4f).SetEase(Ease.OutCubic);
            nextImage.DOColor(Color.clear, 0.4f).SetEase(Ease.OutCubic);
            int nextScene = targetScene == SceneIndex.NULL ? (int)(_clearedRun ? SceneIndex.MainMenu : SceneIndex.Select) : (int)targetScene;
            if (FadeManager.Instance != null)
                FadeManager.Instance.FadeInMoveNextScene(nextScene);
            else
                SceneManager.LoadSceneAsync(nextScene);
        }
    }
}
