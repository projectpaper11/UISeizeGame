using DG.Tweening;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.Tutorials
{
    public class TutorialPointer : MonoBehaviour
    {
        [SerializeField] private RectTransform target;
        [SerializeField] private CanvasGroup group;

        private Transform _anchor;
        private Camera _camera;
        private bool _visible;
        private Vector2 _size;

        public void Focus(Transform anchor, Vector2 size)
        {
            if (_anchor == anchor && _size == size) return;

            _anchor = anchor;
            _size = size;
            var canvas = anchor.GetComponentInParent<Canvas>();
            _camera = canvas && canvas.rootCanvas.renderMode == RenderMode.ScreenSpaceOverlay
                ? null
                : canvas && canvas.rootCanvas.worldCamera ? canvas.rootCanvas.worldCamera : Camera.main;

            target.DOKill();
            target.DOSizeDelta(size, 0.22f).SetLink(gameObject);
            if (!_visible)
            {
                _visible = true;
                PositionFocus(true);
                group.DOKill();
                group.DOFade(1f, 0.18f).SetLink(gameObject);
            }
        }

        public void Hide()
        {
            _anchor = null;
            if (!_visible && group.alpha == 0f) return;
            _visible = false;
            group.DOKill();
            group.DOFade(0f, 0.15f).SetLink(gameObject);
        }

        private void Awake()
        {
            group.interactable = false;
            group.blocksRaycasts = false;
            group.alpha = 0f;
        }

        private void LateUpdate()
        {
            if (_anchor) PositionFocus(false);
        }

        private void PositionFocus(bool immediate)
        {
            var world = _anchor is RectTransform rect ? rect.TransformPoint(rect.rect.center) : _anchor.position;
            var screen = RectTransformUtility.WorldToScreenPoint(_camera, world);
            if (!RectTransformUtility.ScreenPointToWorldPointInRectangle(target, screen, null, out Vector3 focus))
                return;

            target.position = immediate ? focus : Vector3.Lerp(target.position, focus, 1f - Mathf.Exp(-18f * Time.deltaTime));
        }
    }
}
