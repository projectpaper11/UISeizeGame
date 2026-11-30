using UnityEngine;
using UnityEngine.InputSystem;

public class Scrolling : MonoBehaviour
{
    [SerializeField] private RectTransform movingObjects;
    [SerializeField] private float scrollSensivity;
    [SerializeField] private float mouseSensivity;
    [SerializeField] private float smoothTime = 0.12f;

    private float targetX;
    private float velocityX;

    private void OnEnable()
    {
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

        targetX = Mathf.Clamp(targetX, -8000f, 0f);

        Vector2 position = movingObjects.anchoredPosition;
        position.x = Mathf.SmoothDamp(position.x, targetX, ref velocityX, smoothTime);
        movingObjects.anchoredPosition = position;
    }
}