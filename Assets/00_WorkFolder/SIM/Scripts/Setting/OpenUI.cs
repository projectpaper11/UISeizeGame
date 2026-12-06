using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using _00_WorkFolder.PAP._02_Scripts.Skill.Select;

public class OpenUI : MonoBehaviour
{
    [SerializeField] private RectTransform uiRectTransform;
    [SerializeField] private float moveDuration = 0.3f;
    [SerializeField] private float offScreenX = -1920f;
    [SerializeField] private float onScreenX = 0f;
    [SerializeField] private KeyBindController keyBindController;

    private bool isOpen = false;

    // 씬을 넘어 유지되는 설정창 하나 (메인 메뉴 '설정' 버튼이 이걸로 연다)
    public static OpenUI Instance { get; private set; }

    // 설정창이 열려 있는 동안은 전투 단축키를 막는다
    public static bool IsOpen => Instance != null && Instance.isOpen;

    private void Awake()
    {
        if (Instance == null) Instance = this;
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    private void Start()
    {
        if (uiRectTransform != null)
        {
            Vector2 pos = uiRectTransform.anchoredPosition;
            pos.x = offScreenX;
            uiRectTransform.anchoredPosition = pos;
        }
    }

    private void OnEnable() => SceneManager.sceneLoaded += OnSceneLoaded;
    private void OnDisable() => SceneManager.sceneLoaded -= OnSceneLoaded;

    // 씬이 바뀌면 열려 있던 설정창을 바로 닫는다 (씬을 넘어 유지되는 오브젝트라서)
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (!isOpen) return;
        isOpen = false;
        CloseKeyBind();
        Time.timeScale = 1f;
        uiRectTransform.DOKill();
        uiRectTransform.anchoredPosition = new Vector2(offScreenX, uiRectTransform.anchoredPosition.y);
    }

    // 선택 취소(SelectController)가 먼저 ESC를 처리하도록 LateUpdate에서 확인한다
    private void LateUpdate()
    {
        if (Keyboard.current == null || !Keyboard.current.escapeKey.wasPressedThisFrame) return;
        if (!isOpen && SelectController.CancelFrame == Time.frameCount) return;
        // 키 변경 중 ESC는 변경 취소로만 쓴다
        if (KeyBindController.IsRebinding || KeyBindController.RebindEndFrame == Time.frameCount) return;
        // 조작창이 열려 있으면 ESC는 조작창만 닫는다
        if (isOpen && keyBindController != null && keyBindController.IsOpen)
        {
            keyBindController.Close();
            return;
        }
        ToggleUI();
    }

    private void CloseKeyBind()
    {
        if (keyBindController != null) keyBindController.Close();
    }

    public void ButtonQuit()
    {
        ToggleUI();
    }

    // 타이틀로 이동할 때처럼 열려 있으면 닫기만 한다
    public void Close()
    {
        if (isOpen) ToggleUI();
    }

    private void ToggleUI()
    {
        isOpen = !isOpen;
        if (!isOpen) CloseKeyBind();
        if (isOpen) Seize.Audio.SeizeAudio.Instance?.PlayWindowOpen();
        else Seize.Audio.SeizeAudio.Instance?.PlayWindowClose();

        Time.timeScale = isOpen ? 0f : 1f;

        float targetX = isOpen ? onScreenX : offScreenX;

        uiRectTransform.DOAnchorPosX(targetX, moveDuration)
            .SetUpdate(true)
            .SetEase(Ease.OutCubic);
    }
}
