using _00_WorkFolder.KJS._00.Scripts.SeungChun;
using UnityEngine;
using UnityEngine.InputSystem;

public class Scrolling : MonoBehaviour
{
    [SerializeField] private RectTransform movingObjects;
    [SerializeField] private float scrollSensivity;
    [SerializeField] private float mouseSensivity;
    [SerializeField] private float smoothTime = 0.12f;
    [Header("화면 밖에 더 있다는 화살표 힌트")]
    [SerializeField] private RectTransform leftHint;
    [SerializeField] private RectTransform rightHint;
    private ClearData _data;

    private const float AutoScrollSmoothTime = 0.5f; // 들어올 때 최신 노드로 천천히 이동
    private const float HintBobDistance = 12f;       // 화살표가 좌우로 흔들리는 거리
    private const float HintBobSpeed = 4f;
    private const float EdgeMargin = 5f;             // 끝에 거의 닿았으면 화살표를 끈다

    private bool _autoScrolling;
    private Vector2 _leftHintBase;
    private Vector2 _rightHintBase;


    private float[] limits =
    {
        -200,
        -1200,
        -2300,
        -3500,
        -5000,
        -6000,
        -7000,
        -8100,
        -9800,
    };
    private int _maxUnlockedLevel;
    private float targetX;
    private float velocityX;

    private void OnEnable()
    {
        SeungChunManager.TryLoad(out _data);
        _maxUnlockedLevel = Mathf.Clamp(_data.ClearCount, 0, limits.Length-1);
        // 가장 최근에 열린 노드가 화면 가운데 오도록 자동으로 이동한다
        targetX = limits[_maxUnlockedLevel];
        velocityX = 0f;
        _autoScrolling = true;

        if (leftHint != null) _leftHintBase = leftHint.anchoredPosition;
        if (rightHint != null) _rightHintBase = rightHint.anchoredPosition;
    }

    private void Update()
    {
        if (Mouse.current != null)
        {
            float wheelY = Mouse.current.scroll.ReadValue().y;
            if (wheelY != 0f)
            {
                targetX += Mathf.Sign(wheelY) * 34f * scrollSensivity;
                _autoScrolling = false;
            }

            if (Mouse.current.leftButton.isPressed)
            {
                targetX += Mouse.current.delta.ReadValue().x * mouseSensivity;
                _autoScrolling = false;
            }
        }

        targetX = Mathf.Clamp(targetX, limits[_maxUnlockedLevel], 0f);

        Vector2 position = movingObjects.anchoredPosition;
        float smooth = _autoScrolling ? AutoScrollSmoothTime : smoothTime;
        position.x = Mathf.SmoothDamp(position.x, targetX, ref velocityX, smooth);
        movingObjects.anchoredPosition = position;

        UpdateHints(position.x);
    }

    // 왼쪽/오른쪽에 아직 볼 노드가 있으면 그쪽 화살표를 켜고 살짝 흔든다
    private void UpdateHints(float x)
    {
        float bob = Mathf.Sin(Time.unscaledTime * HintBobSpeed) * HintBobDistance;

        if (leftHint != null)
        {
            bool canGoLeft = x < -EdgeMargin;
            leftHint.gameObject.SetActive(canGoLeft);
            leftHint.anchoredPosition = _leftHintBase + new Vector2(-bob, 0f);
        }

        if (rightHint != null)
        {
            bool canGoRight = x > limits[_maxUnlockedLevel] + EdgeMargin;
            rightHint.gameObject.SetActive(canGoRight);
            rightHint.anchoredPosition = _rightHintBase + new Vector2(bob, 0f);
        }
    }
}