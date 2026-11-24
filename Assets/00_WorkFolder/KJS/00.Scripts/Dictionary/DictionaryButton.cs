using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace _00_WorkFolder.KJS._00.Scripts.Dictionary
{
    public class DictionaryButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        //[SerializeField] private Image image;
        [SerializeField] private TextMeshProUGUI text;
        [SerializeField] private RectTransform dictionary;
        [SerializeField] private Sprite[] backgroundStains = System.Array.Empty<Sprite>();
        [SerializeField] private Image background;
        [SerializeField, Min(0.02f)] private float frameInterval = 0.12f;
        [SerializeField] private DictionaryPaintTransition paintTransition;
        [SerializeField] private DictionaryHoverAnimation hoverAnimation;
        [SerializeField] private string[] hoverCategories = System.Array.Empty<string>();
        [SerializeField] private PassiveHoverAnimation passiveHoverAnimation;
        [SerializeField] private SkillHoverAnimation skillHoverAnimation;

        private const float HoverDuration = 0.1f;

        private RectTransform rect;
        private Vector3 normalScale;
        private Sequence hoverTween;
        private bool isHovered;
        private int frameIndex;
        private float nextFrameTime;

        private void Awake()
        {
            rect = GetComponent<RectTransform>();
            normalScale = rect.localScale;
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            isHovered = true;
            frameIndex = 0;
            nextFrameTime = Time.unscaledTime + frameInterval;

            if (background != null && backgroundStains.Length > 0)
                background.sprite = backgroundStains[frameIndex];

            AnimateHover(true);
            hoverAnimation?.Show(this, hoverCategories);
            passiveHoverAnimation?.Show();
            skillHoverAnimation?.Show();
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            isHovered = false;
            AnimateHover(false);
            hoverAnimation?.Hide(this);
            passiveHoverAnimation?.Hide();
            skillHoverAnimation?.Hide();
        }

        private void Update()
        {
            if (!isHovered || background == null || backgroundStains.Length < 2 || Time.unscaledTime < nextFrameTime)
                return;

            frameIndex = (frameIndex + 1) % backgroundStains.Length;
            background.sprite = backgroundStains[frameIndex];
            nextFrameTime = Time.unscaledTime + frameInterval;
        }

        private void AnimateHover(bool show)
        {
            float alpha = show ? 1f : 0f;
            Vector3 scale = show ? normalScale * 1.05f : normalScale;
            Color color = show ? Color.black : Color.white;
            hoverTween?.Kill();
            hoverTween = DOTween.Sequence().SetUpdate(true)
                .Append(rect.DOScale(scale, HoverDuration));

            // if (image != null)
            //     hoverTween.Join(image.DOFade(alpha, HoverDuration));
            hoverTween.Join(text.DOColor(color,HoverDuration));
            if (background != null)
                hoverTween.Join(background.DOFade(alpha, HoverDuration));
        }

        private void OnDisable()
        {
            isHovered = false;
            hoverAnimation?.Hide(this);
            passiveHoverAnimation?.Hide();
            skillHoverAnimation?.Hide();
            hoverTween?.Kill();
            hoverTween = null;
            rect.localScale = normalScale;
            text.DOColor(Color.white, HoverDuration);
            //HideImage(image);
            HideImage(background);
        }

        private static void HideImage(Image target)
        {
            if (target == null)
                return;

            Color color = target.color;
            color.a = 0f;
            target.color = color;
        }

        public void Open()
        {
            hoverAnimation?.Hide();
            passiveHoverAnimation?.Hide();
            skillHoverAnimation?.Hide();
            if (paintTransition != null && paintTransition.isActiveAndEnabled)
                paintTransition.Open(dictionary.gameObject);
            else
                dictionary.gameObject.SetActive(true);
        }

        public void Close()
        {
            if (paintTransition != null && paintTransition.isActiveAndEnabled)
                paintTransition.Close(dictionary.gameObject);
            else
                dictionary.gameObject.SetActive(false);
        }
    }
}
