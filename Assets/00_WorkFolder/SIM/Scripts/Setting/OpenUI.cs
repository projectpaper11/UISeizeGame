using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;

public class OpenUI : MonoBehaviour
{
    [SerializeField] private RectTransform uiRectTransform;
    [SerializeField] private float moveDuration = 0.3f;
    [SerializeField] private float offScreenX = -1920f;
    [SerializeField] private float onScreenX = 0f;

    private bool isOpen = false;

    private void Start()
    {
        if (uiRectTransform != null)
        {
            Vector2 pos = uiRectTransform.anchoredPosition;
            pos.x = offScreenX;
            uiRectTransform.anchoredPosition = pos;
        }
    }

    private void Update()
    {
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            ToggleUI();
        }
    }

    public void ButtonQuit()
    {
        ToggleUI();
    }

    private void ToggleUI()
    {
        isOpen = !isOpen;

        Time.timeScale = isOpen ? 0f : 1f;

        float targetX = isOpen ? onScreenX : offScreenX;

        uiRectTransform.DOAnchorPosX(targetX, moveDuration)
            .SetUpdate(true)
            .SetEase(Ease.OutCubic);
    }
}
