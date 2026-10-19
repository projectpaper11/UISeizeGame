using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace _00_WorkFolder.PAP._02_Scripts.MainSystems
{
    public class CursorManager : MonoBehaviour
    {
        public static CursorManager Instance { get; private set; }

        [SerializeField] private Texture2D normal;
        [SerializeField] private Texture2D click;
        [SerializeField] private Image targetCursor;

        private Transform _anchorTarget;
        
        private void Awake()
        {
            {
                Instance = this;
                ChangeCursor(CursorType.Normal);
            }
        }

        private void Update()
        {
            ChangeClickCursor();
            targetCursor.transform.rotation *= Quaternion.Euler(0, 0, -100f * Time.deltaTime);
            targetCursor.transform.position = Vector3.Lerp(targetCursor.transform.position,  
                _anchorTarget ? _anchorTarget.position : (Vector2)Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue()), 
                6f * Time.deltaTime);
        }

        private void ChangeClickCursor()
        {
            if (Mouse.current.leftButton.isPressed)
            {
                ChangeCursor(CursorType.Click);
            }
            else
            {
                ChangeCursor(CursorType.Normal);
            }
        }

        public void ChangeCursor(CursorType type)
        {
            switch (type)
            {
                case CursorType.Normal:
                    Cursor.SetCursor(normal, new Vector2(20f,20f), CursorMode.ForceSoftware);
                    break;
                case CursorType.Click:
                    Cursor.SetCursor(click, new Vector2(20f,20f), CursorMode.ForceSoftware);
                    break;
            }
        }

        public void CursorVisible(bool active)
        {
            Cursor.visible = active;
        }

        public void ActiveTarget()
        {
            targetCursor.transform.position = (Vector2)Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            targetCursor.DOFade(1f, 0.2f);
        }

        public void DeactiveTarget()
        {
            targetCursor.transform.DOScale(1.5f, 0.2f).OnComplete(() => targetCursor.transform.localScale = Vector3.one);
            targetCursor.DOFade(0f, 0.2f);
        }

        public void AnchorTarget(Transform trm)
        {
            _anchorTarget = trm;
        }
    }
}