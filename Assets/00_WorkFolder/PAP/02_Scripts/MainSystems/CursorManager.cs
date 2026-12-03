using System.Collections.Generic;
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
        [SerializeField] private List<Image> targetCursors;

        private Transform _anchorTarget;
        private List<Transform> _anchorTargets;
        private List<Tween> _tweens;
        
        private void Awake()
        {
            Instance = this;
            ChangeCursor(CursorType.Normal);
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }

        private void Update()
        {
            var mouse = Mouse.current;
            if (mouse == null)
                return;

            ChangeClickCursor(mouse);
            if (!targetCursor)
                return;

            targetCursor.transform.rotation *= Quaternion.Euler(0, 0, -100f * Time.deltaTime);
            if (_anchorTargets != null)
            {
                for (int i = 0; i < _anchorTargets.Count; i++)
                {
                    targetCursors[i].transform.rotation *= Quaternion.Euler(0, 0, -100f * Time.deltaTime);
                    targetCursors[i].transform.position = Vector3.Lerp(targetCursors[i].transform.position ,_anchorTargets[i].position, 6f * Time.deltaTime);
                }
            }
            else
            {
                targetCursor.transform.position = Vector3.Lerp(targetCursor.transform.position,
                    _anchorTarget ? _anchorTarget.position : (Vector2)Camera.main!.ScreenToWorldPoint(mouse.position.ReadValue()),
                    6f * Time.deltaTime);
            }
        }

        private void ChangeClickCursor(Mouse mouse)
        {
            if (mouse.leftButton.isPressed)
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
            if (!targetCursor)
                return;

            targetCursor.transform.position = (Vector2)Camera.main!.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            _tweens = new List<Tween>()
            {
                targetCursor.DOFade(1f, 0.2f)
            };
        }

        public void DeActiveTarget()
        {
            _anchorTargets = null;
            _anchorTarget = null;
            if (!targetCursor)
                return;

            foreach (Image t in targetCursors)
            {
                t.transform.DOScale(1.5f, 0.2f).OnComplete(() => t.transform.localScale = Vector3.one);
                t.DOFade(0, 0.2f);
            }
            
            targetCursor.transform.DOScale(1.5f, 0.2f).OnComplete(() => targetCursor.transform.localScale = Vector3.one);
            targetCursor.DOFade(0f, 0.2f);
        }

        public void AnchorTarget(Transform trm)
        {
            _anchorTarget = trm;
        }

        public void AnchorTargets(List<Transform> trms)
        {
            if (!targetCursor)
                return;

            _anchorTargets = trms;
            if (_anchorTargets != null)
            {
                if (_tweens != null)
                {
                    foreach (Tween tween in _tweens)
                    {
                        tween.Kill();
                    }
                    _tweens.Clear();
                }
                targetCursor.DOFade(0f, 0f);
                for (int i = 0; i < _anchorTargets.Count; i++)
                {
                    targetCursors[i].transform.position = targetCursor.transform.position;
                    targetCursors[i].color = Color.white;
                }
            }
            else
            {
                _tweens = new List<Tween>();
                targetCursor.transform.position = (Vector2)Camera.main!.ScreenToWorldPoint(Mouse.current.position.ReadValue());
                for (int i = 0; i < targetCursors.Count; i++)
                {
                    _tweens.Add(targetCursors[i].transform.DOMove(targetCursor.transform.position, 0.2f));
                    _tweens.Add(targetCursors[i].DOFade(0f, 0.2f));
                }
                _tweens.Add(targetCursor.DOFade(1f, 0.2f));
            }
        }
    }
}
