using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;

public class Scrolling : MonoBehaviour
{

    [SerializeField] private RectTransform movingObjects;
    [SerializeField] private float scrollSensivity;
    [SerializeField] private float mouseSensivity;
    
    private void Update()
    {
        if(Mouse.current.scroll == null)
        {
            return;
        }

        if(Mouse.current.scroll.ReadValue().y > 0f)
        {
            Debug.Log(Mouse.current.scroll.ReadValue().y);

            ScrollMove(1f);
        }
        else if (Mouse.current.scroll.ReadValue().y < 0f)
        {
            Debug.Log(Mouse.current.scroll.ReadValue().y);

            ScrollMove(-1f);
        }

        if(!Mouse.current.leftButton.isPressed)
            return;

        movingObjects.DOAnchorPosX(Mathf.Clamp(movingObjects.anchoredPosition.x + Mouse.current.delta.ReadValue().x * mouseSensivity, -9000, 0), 0.1f).
            SetEase(Ease.OutCubic).OnComplete(() =>
            {
                movingObjects.DOAnchorPosX(Mathf.Clamp(movingObjects.anchoredPosition.x + ((Mouse.current.delta.ReadValue().x * mouseSensivity) / 10), -9000, 0), 0.1f);
            });

    }

    private void ScrollMove(float dir)
    {
        movingObjects.
            DOAnchorPosX(Mathf.Clamp(movingObjects.anchoredPosition.x + (34 * dir * scrollSensivity) , -9000, 0) ,0.1f).
            SetEase(Ease.OutCubic).OnComplete(()=>
            {
                movingObjects.DOAnchorPosX(Mathf.Clamp(movingObjects.anchoredPosition.x + ((34 * dir * scrollSensivity) / 10), -9000, 0), 0.1f);
            });
    }
}
