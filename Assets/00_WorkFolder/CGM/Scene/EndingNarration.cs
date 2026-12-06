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
        "..시즈야.",
        "미안해. 오래 기다리게 했지.",
        "나는.. 나는...",
        "이제 돌아가렴. 아직은 아니란다.",
        "엄마는?",
        "엄마는 이야기 속에 있을게. 네가 책을 펼치면, 언제든.",
        "……다녀올게.",
        "-끝-",
        "사슬은 풀렸지만, 사라지지는 않는다.",
        "어디선가 또 누군가가 자기 마음을 사슬로 감고 있을 것이다.",
        "그러면 그 아이도 언젠가 사슬을 따라 올라오겠지.",
        "……그때도, 이야기는 기다리고 있을 거야.",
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
