using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace _00_WorkFolder.KJS._00.Scripts.Dictionary
{
    [RequireComponent(typeof(Image))]
    public class DictionaryPaintTransition : MonoBehaviour
    {
        [SerializeField] private Image paint;
        [SerializeField, Min(0.01f)] private float duration = 0.65f;
        [SerializeField] private bool sameDirectionOnClose;

        private Image inputBlocker;
        private Sequence wipe;

        private void Awake()
        {
            inputBlocker = GetComponent<Image>();
        }

        public void Open(GameObject dictionary)
        {
            SetOpen(dictionary, true);
        }

        public void Close(GameObject dictionary)
        {
            SetOpen(dictionary, false);
        }

        private void SetOpen(GameObject dictionary, bool open)
        {
            if (wipe != null || dictionary.activeSelf == open)
                return;

            RectTransform paintRect = paint.rectTransform;
            float travel = (inputBlocker.rectTransform.rect.width + paintRect.rect.width) * 0.5f;
            float startX = open || sameDirectionOnClose ? travel : -travel;
            paintRect.anchoredPosition = new Vector2(startX, 0f);
            paint.enabled = true;
            inputBlocker.raycastTarget = true;

            wipe = DOTween.Sequence()
                .SetUpdate(true)
                .Append(paintRect.DOAnchorPosX(-startX, duration).SetEase(Ease.InOutSine))
                .InsertCallback(duration * 0.5f, () => dictionary.SetActive(open))
                .OnKill(Finish);
        }

        private void OnDisable()
        {
            wipe?.Kill();
        }

        private void Finish()
        {
            paint.enabled = false;
            inputBlocker.raycastTarget = false;
            wipe = null;
        }
    }
}
