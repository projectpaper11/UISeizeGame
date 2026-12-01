using _00_WorkFolder.KJS._00.Scripts.SeungChun;
using UnityEngine;
using UnityEngine.InputSystem;

public class Scrolling : MonoBehaviour
{
    [SerializeField] private RectTransform movingObjects;
    [SerializeField] private float scrollSensivity;
    [SerializeField] private float mouseSensivity;
    [SerializeField] private float smoothTime = 0.12f;
    private ClearData _data;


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
        targetX = movingObjects.anchoredPosition.x;
        velocityX = 0f;
    }

    private void Update()
    {
        if (Mouse.current != null)
        {
            float wheelY = Mouse.current.scroll.ReadValue().y;
            if (wheelY != 0f)
            {
                targetX += Mathf.Sign(wheelY) * 34f * scrollSensivity;
            }

            if (Mouse.current.leftButton.isPressed)
            {
                targetX += Mouse.current.delta.ReadValue().x * mouseSensivity;
            }
        }

        targetX = Mathf.Clamp(targetX, limits[_maxUnlockedLevel], 0f);

        Vector2 position = movingObjects.anchoredPosition;
        position.x = Mathf.SmoothDamp(position.x, targetX, ref velocityX, smoothTime);
        movingObjects.anchoredPosition = position;
    }
}