using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.SO;
using _00_WorkFolder.PAP._02_Scripts.StatusEffects.SO;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Febucci.UI;
using UnityEngine;
using UnityEngine.InputSystem;

namespace _00_WorkFolder.PAP._02_Scripts.UI
{
    // 전투 씬에서 검은 화면에 짧은 대사를 한 줄씩 보여 준다 (보스 처치 뒤, 최종전 시작, 보스 2페이즈).
    // 클릭이나 Space/Enter로 넘긴다. 보여 주는 동안에는 전투 단축키와 다음 턴 진행이 멈춘다.
    public class StoryInterlude : MonoBehaviour
    {
        private const float PanelFadeInSeconds = 0.6f;
        private const float PanelFadeOutSeconds = 0.5f;
        private const float LineFadeOutSeconds = 0.35f;
        private const float LineGapSeconds = 0.12f;

        [SerializeField] private GameObject panel;
        [SerializeField] private CanvasGroup panelGroup;
        [SerializeField] private CanvasGroup lineGroup;
        [SerializeField] private TypewriterByCharacter writer;
        [SerializeField] private CurrentGameDataSO gameData;
        [SerializeField] private UnitDataSO secondPhaseBoss; // 이 보스가 전투 중에 나타나면 페이즈 전환 대사를 보여 준다

        private static readonly string[] AfterFirstBoss =
        {
            "사슬 하나가 풀렸다.",
            "어디선가 책장 넘기는 소리가 들렸다.",
            "\"……그래서 공주는 사과를 한 입 베어 물었단다.\"",
            "이 목소리를, 나는 알고 있다.",
        };

        private static readonly string[] AfterSecondBoss =
        {
            "또 하나의 사슬이 풀렸다.",
            "병원 냄새. 하얀 침대. 내 손을 꼭 잡은 손.",
            "\"엄마 금방 다녀올게. 착하게 기다리고 있어.\"",
            "나는 기다렸다. 아무도 오지 않았다.",
            "그래서 사슬로 감았다. 기다린 날들도, 그 목소리도, 전부.",
        };

        private static readonly string[] FinalBattleStart =
        {
            "마지막 사슬 너머에 누군가 서 있다.",
            "손을 뻗었지만, 사슬이 움직이지 않는다.",
            "이 사람에게서는…… 빼앗을 것이 없다.",
        };

        private static readonly string[] SecondPhase =
        {
            "……",
            "마리아. 이름만 남아 있던 사람.",
            "\"많이 컸구나, 시즈야.\"",
            "……왜, 이제 와서.",
            "\"그럼 보여 주렴. 이제 혼자서도 걸어갈 수 있다는 걸.\"",
        };

        public static StoryInterlude Instance { get; private set; }
        public static bool IsPlaying => Instance != null && Instance._playing;

        private bool _playing;

        private void Awake()
        {
            Instance = this;
            // 최종전은 씬이 열리자마자 검은 화면 그대로 대사를 시작한다 (전장이 잠깐 비치지 않게)
            panel.SetActive(gameData.IsFinalStage);
            if (gameData.IsFinalStage)
                PlayAsync(FinalBattleStart).Forget();
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        // 방금 이긴 보스가 몇 번째 보스인지 보고 막간 대사를 고른다. 보스가 아니면 null.
        public static string[] LinesAfterBoss(CurrentGameDataSO data)
        {
            if (!data.IsBossStage || data.IsFinalStage) return null;

            int bossOrder = 0;
            for (int i = 0; i < data.CurrentStage; i++)
                if (CurrentGameDataSO.GetStageInfo(i).boss) bossOrder++;

            if (bossOrder == 0) return AfterFirstBoss;
            if (bossOrder == 1) return AfterSecondBoss;
            return null;
        }

        public void OnBossSpawned(UnitDataSO data)
        {
            if (data == secondPhaseBoss)
                PlayAsync(SecondPhase).Forget();
        }

        // holdBlack: 끝난 뒤 검은 화면을 걷지 않는다 (바로 다음 씬으로 넘어갈 때 화면이 한 번 비쳤다 다시 어두워지지 않게)
        public async UniTask PlayAsync(string[] lines, bool holdBlack = false)
        {
            if (lines == null || _playing) return;

            _playing = true;
            BattleInput.Map?.Disable();
            lineGroup.alpha = 1f;
            bool fadeIn = !panel.activeSelf;
            if (fadeIn)
            {
                panelGroup.alpha = 0f;
                panel.SetActive(true);
            }
            // 텍스트는 패널이 켜진 뒤에 비운다 (꺼진 상태에서 건드리면 TMP가 초기화 전이라 예외가 난다)
            writer.ShowText("");
            if (fadeIn)
                await FadeAsync(panelGroup, 1f, PanelFadeInSeconds);

            for (int i = 0; i < lines.Length; i++)
            {
                lineGroup.alpha = 1f;
                writer.ShowText(lines[i]);
                await WaitPressAsync();
                // 글자가 나오는 중에 누르면 먼저 끝까지 보여 준다
                if (writer.isShowingText)
                {
                    writer.SkipTypewriter();
                    await WaitPressAsync();
                }

                // 다음 줄로 넘어갈 때 지금 줄을 스르륵 지운다 (마지막 줄은 패널과 함께 사라진다)
                if (i < lines.Length - 1)
                {
                    await FadeAsync(lineGroup, 0f, LineFadeOutSeconds);
                    await UniTask.Delay(System.TimeSpan.FromSeconds(LineGapSeconds), ignoreTimeScale: true);
                }
            }

            if (holdBlack)
            {
                await FadeAsync(lineGroup, 0f, PanelFadeOutSeconds);
                BattleInput.Map?.Enable();
                _playing = false;
                return;
            }

            await FadeAsync(panelGroup, 0f, PanelFadeOutSeconds);
            panel.SetActive(false);
            // 마지막으로 누른 Space가 턴 종료로 이어지지 않게 한 프레임 뒤에 단축키를 켠다
            await UniTask.NextFrame();
            BattleInput.Map?.Enable();
            _playing = false;
        }

        private async UniTask FadeAsync(CanvasGroup target, float alpha, float seconds) =>
            await target.DOFade(alpha, seconds).SetEase(Ease.OutSine).SetUpdate(true).SetLink(gameObject)
                .ToUniTask(cancellationToken: this.GetCancellationTokenOnDestroy());

        private static async UniTask WaitPressAsync()
        {
            await UniTask.NextFrame();
            await UniTask.WaitUntil(PressedNext);
        }

        private static bool PressedNext()
        {
            bool click = Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
            bool key = Keyboard.current != null &&
                       (Keyboard.current.spaceKey.wasPressedThisFrame || Keyboard.current.enterKey.wasPressedThisFrame);
            return click || key;
        }
    }
}
