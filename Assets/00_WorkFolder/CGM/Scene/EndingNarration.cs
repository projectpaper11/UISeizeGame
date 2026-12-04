using System.Collections;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Febucci.UI;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// 엔딩 컷씬 전에 검은 화면에서 멘트를 한 줄씩 타자기로 보여 준다. 클릭하면 다음 줄로 넘어간다.
[DisallowMultipleComponent]
public class EndingNarration : MonoBehaviour
{
    [SerializeField] private GameObject narrationRoot;
    [SerializeField] private CanvasGroup textGroup;
    [SerializeField] private TypewriterByCharacter writer;
    [SerializeField] private EndingCutscene cutscene;
    [SerializeField] private Image background;
    [SerializeField] private TMP_Text narrationText;

    private const float StartDelay = 1.5f;
    private const float TextFadeOutTime = 1.2f;
    private const float InvertTime = 1.5f;      // -끝- 이후 흰 배경·검은 글씨 → 검은 배경·흰 글씨로 바뀌는 시간
    private const string InvertAfterLine = "-끝-";

    private static readonly string[] Lines =
    {
        "...",
        "엄마..?",
        "..시즈야",
        "나는.. 나는...",
        "다시 돌아왔어.",
        "이젠 우리도 다시 시작 하는거야..",
        "-끝-",
        "하지만 죽여온 업들은 어떤가요?",
        "사슬을 통해 해방되었지만.",
        "그 과정을 통해 묶여온 사슬들은",
        "영원히 그들의 무게를 더할 뿐이죠",
        "그리고 어디선가 다시 반복됩니다.",
        "바닥에 끌려 내려쳐지는 고통의 소리들..",
        "다시 사슬은 그들의 마음을 걸어 잠궈",
        "속박 하기를 반복하죠.",
        "...",
        "하지만 이 또한",
        "성장의 과정중 하나일 뿐이니.",
        "이것이 나아가는 과정이길 바랍니다.",
    };

    private IEnumerator script;
    private bool isPlaying;

    private void Start()
    {
        narrationRoot.SetActive(true);
        textGroup.alpha = 1f;
        background.color = Color.white;
        narrationText.color = Color.black;
        writer.ShowText(string.Empty);
        DOVirtual.DelayedCall(StartDelay, Begin).ToUniTask().Forget();
    }

    private void Begin()
    {
        script = Script();
        isPlaying = true;
        script.MoveNext();
    }

    private IEnumerator Script()
    {
        foreach (string line in Lines)
        {
            writer.ShowText(line);
            yield return null;

            if (line == InvertAfterLine)
            {
                InvertColorsAsync().Forget();
                yield return null;
            }
        }

        isPlaying = false;
        FinishAsync().Forget();
    }

    // -끝- 다음 클릭에서 색을 뒤집고, 다 바뀌면 다음 줄로 넘어간다 (바뀌는 동안은 입력을 막는다)
    private async UniTaskVoid InvertColorsAsync()
    {
        isPlaying = false;
        await UniTask.WhenAll(
            background.DOColor(Color.black, InvertTime).SetEase(Ease.InOutSine).ToUniTask(),
            narrationText.DOColor(Color.white, InvertTime).SetEase(Ease.InOutSine).ToUniTask());
        isPlaying = true;
        script.MoveNext();
    }

    private void Update()
    {
        if (!isPlaying || !PressedNext()) return;

        if (writer.isShowingText)
            writer.SkipTypewriter();
        else
            script.MoveNext();
    }

    private static bool PressedNext()
    {
        bool click = Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
        bool key = Keyboard.current != null &&
                   (Keyboard.current.spaceKey.wasPressedThisFrame || Keyboard.current.enterKey.wasPressedThisFrame);
        return click || key;
    }

    private async UniTaskVoid FinishAsync()
    {
        await textGroup.DOFade(0f, TextFadeOutTime).ToUniTask();

        cutscene.enabled = true;
        await UniTask.NextFrame();
        narrationRoot.SetActive(false);
    }
}
