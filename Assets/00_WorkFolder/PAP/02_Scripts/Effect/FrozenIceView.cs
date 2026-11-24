using _00_WorkFolder.PAP._02_Scripts.StatusEffects;
using DG.Tweening;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.Effect
{
    public sealed class FrozenIceView : MonoBehaviour
    {
        private StatusInstance _actionBlock;
        private SpriteRenderer _renderer;
        private Sequence _animation;
        private bool _releasing;

        internal static void Show(Transform parent, SpriteRenderer portrait, Bounds bounds, Sprite shell,
            StatusInstance actionBlock)
        {
            Vector3 worldScale = parent.lossyScale;
            Vector3 shellSize = shell.bounds.size;
            if (Mathf.Approximately(worldScale.x, 0f) || Mathf.Approximately(worldScale.y, 0f) ||
                shellSize.x <= 0f || shellSize.y <= 0f)
                return;

            var overlay = new GameObject("Frozen Ice", typeof(SpriteRenderer), typeof(FrozenIceView));
            overlay.layer = portrait.gameObject.layer;
            overlay.transform.SetParent(parent, false);
            overlay.transform.localPosition = parent.InverseTransformPoint(bounds.center + Vector3.up * (bounds.size.y * 0.04f));

            var finalScale = new Vector3(
                bounds.size.x * 1.16f / (Mathf.Abs(worldScale.x) * shellSize.x),
                bounds.size.y * 1.25f / (Mathf.Abs(worldScale.y) * shellSize.y), 1f);
            overlay.GetComponent<FrozenIceView>().Initialize(portrait, shell, finalScale, actionBlock);
        }

        private void Initialize(SpriteRenderer portrait, Sprite shell, Vector3 finalScale, StatusInstance actionBlock)
        {
            _actionBlock = actionBlock;
            _renderer = GetComponent<SpriteRenderer>();
            _renderer.sprite = shell;
            _renderer.sortingLayerID = portrait.sortingLayerID;
            _renderer.sortingOrder = portrait.sortingOrder + 1;
            _renderer.sharedMaterial = portrait.sharedMaterial;
            _renderer.color = new Color(0.94f, 0.98f, 1f, 0f);

            transform.localScale = Vector3.Scale(finalScale, new Vector3(0.86f, 0.64f, 1f));
            _animation = DOTween.Sequence().SetLink(gameObject)
                .Append(transform.DOScale(finalScale, 0.14f).SetEase(Ease.OutBack))
                .Join(_renderer.DOFade(0.84f, 0.055f))
                .Insert(0.065f, _renderer.DOFade(0.56f, 0.12f));
        }

        private void LateUpdate()
        {
            if (_releasing) return;

            var owner = _actionBlock.owner;
            if (!owner.IsDead && owner.StatusInstances.Contains(_actionBlock)) return;

            _releasing = true;
            _animation?.Kill();
            _animation = DOTween.Sequence().SetLink(gameObject)
                .Append(_renderer.DOFade(0f, 0.18f).SetEase(Ease.InQuad))
                .Join(transform.DOScale(Vector3.Scale(transform.localScale, new Vector3(1.06f, 0.90f, 1f)), 0.18f))
                .OnComplete(() => Destroy(gameObject));
        }

        private void OnDestroy() => _animation?.Kill();
    }
}
