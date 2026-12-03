using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// 설정창의 조작 키 변경. 버튼을 누르면 다음에 누른 키로 바뀌고(ESC는 취소),
/// 이미 다른 단축키가 쓰던 키면 두 키를 서로 바꾼다.
/// keyButtons / keyTexts 순서: 턴 넘기기, 유닛 선택, 스킬 1~4
/// </summary>
public class KeyBindController : MonoBehaviour
{
    [SerializeField] private Button[] keyButtons;
    [SerializeField] private TMP_Text[] keyTexts;
    [SerializeField] private Button resetButton;

    private const string WaitingText = "키 입력...";
    private const float MatchWaitSeconds = 0.1f;

    private static readonly string[] ActionNames =
    {
        BattleInput.EndTurn, BattleInput.NextUnit,
        BattleInput.Skills[0], BattleInput.Skills[1], BattleInput.Skills[2], BattleInput.Skills[3]
    };

    public static bool IsRebinding { get; private set; }

    // 키 변경이 끝난 프레임 (그 ESC로 설정창이 닫히지 않게 한다)
    public static int RebindEndFrame { get; private set; } = -1;

    private InputActionRebindingExtensions.RebindingOperation _operation;

    public bool IsOpen => gameObject.activeSelf;

    // 설정창의 '조작' 버튼에 연결 (조작창을 열고 닫는다)
    public void Toggle() => gameObject.SetActive(!gameObject.activeSelf);

    public void Close() => gameObject.SetActive(false);

    private void Awake()
    {
        for (int i = 0; i < keyButtons.Length && i < ActionNames.Length; i++)
        {
            int index = i;
            keyButtons[i].onClick.AddListener(() => StartRebind(index));
        }
        if (resetButton != null) resetButton.onClick.AddListener(ResetAll);
    }

    private void OnEnable() => RefreshAll();

    private void OnDisable() => _operation?.Cancel();

    private void OnDestroy()
    {
        _operation?.Dispose();
        _operation = null;
        IsRebinding = false;
    }

    private void StartRebind(int index)
    {
        if (IsRebinding) return;
        InputAction action = BattleInput.Find(ActionNames[index]);
        if (action == null) return;

        string oldPath = action.bindings[0].effectivePath;
        keyTexts[index].text = WaitingText;
        IsRebinding = true;
        action.Disable();

        _operation = action.PerformInteractiveRebinding(0)
            .WithControlsHavingToMatchPath("<Keyboard>")
            .WithCancelingThrough("<Keyboard>/escape")
            .OnMatchWaitForAnother(MatchWaitSeconds)
            .OnComplete(_ => FinishRebind(action, oldPath, true))
            .OnCancel(_ => FinishRebind(action, oldPath, false))
            .Start();
    }

    private void FinishRebind(InputAction action, string oldPath, bool completed)
    {
        _operation?.Dispose();
        _operation = null;
        IsRebinding = false;
        RebindEndFrame = Time.frameCount;
        action.Enable();

        if (completed) SwapDuplicate(action, oldPath);
        BattleInput.Save();
        RefreshAll();
    }

    // 새 키를 이미 쓰던 다른 단축키에는 원래 키를 넘겨준다
    private static void SwapDuplicate(InputAction changed, string oldPath)
    {
        string newPath = changed.bindings[0].effectivePath;
        if (newPath == oldPath) return;

        foreach (string actionName in ActionNames)
        {
            InputAction other = BattleInput.Find(actionName);
            if (other == null || other == changed) continue;
            if (other.bindings[0].effectivePath != newPath) continue;
            other.ApplyBindingOverride(0, oldPath);
        }
    }

    private void ResetAll()
    {
        if (IsRebinding) return;
        BattleInput.ResetAll();
        RefreshAll();
    }

    private void RefreshAll()
    {
        for (int i = 0; i < keyTexts.Length && i < ActionNames.Length; i++)
        {
            InputAction action = BattleInput.Find(ActionNames[i]);
            keyTexts[i].text = action == null ? "-" : action.GetBindingDisplayString(0);
        }
    }
}
