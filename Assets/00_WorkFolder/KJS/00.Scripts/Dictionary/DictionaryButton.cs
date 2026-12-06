using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace _00_WorkFolder.KJS._00.Scripts.Dictionary
{
    public class DictionaryButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [SerializeField] private TextMeshProUGUI text;
        [SerializeField] private RectTransform dictionary;
        [SerializeField] private DictionaryPaintTransition paintTransition;
        [SerializeField] private DictionaryHoverAnimation hoverAnimation;
        [SerializeField] private string[] hoverCategories = System.Array.Empty<string>();
        [SerializeField] private PassiveHoverAnimation passiveHoverAnimation;
        [SerializeField] private SkillHoverAnimation skillHoverAnimation;

        private const float HoverDuration = 0.1f;

        private RectTransform rect;
        private Vector3 normalScale;
        private Sequence hoverTween;

        private void Awake()
        {
            rect = GetComponent<RectTransform>();
            normalScale = rect.localScale;
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            Seize.Audio.SeizeAudio.Instance?.PlayUiHover();
            AnimateHover(true);
            hoverAnimation?.Show(this, hoverCategories);
            passiveHoverAnimation?.Show();
            skillHoverAnimation?.Show();
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            AnimateHover(false);
            hoverAnimation?.Hide(this);
            passiveHoverAnimation?.Hide();
            skillHoverAnimation?.Hide();
        }

        private void AnimateHover(bool show)
        {
            Vector3 scale = show ? normalScale * 1.05f : normalScale;
            Color color = show ? Color.black : Color.white;
            hoverTween?.Kill();
            hoverTween = DOTween.Sequence().SetUpdate(true)
                .Append(rect.DOScale(scale, HoverDuration))
                .Join(text.DOColor(color, HoverDuration));
        }

        private void OnDisable()
        {
            hoverAnimation?.Hide(this);
            passiveHoverAnimation?.Hide();
            skillHoverAnimation?.Hide();
            hoverTween?.Kill();
            hoverTween = null;
            rect.localScale = normalScale;
            text.color = Color.white;
        }

        public void Open()
        {
            Seize.Audio.SeizeAudio.Instance?.PlayPageFlip();   // 도감 탭을 펼치는 책장 소리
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
            Seize.Audio.SeizeAudio.Instance?.PlayPageFlip(false);
            if (paintTransition != null && paintTransition.isActiveAndEnabled)
                paintTransition.Close(dictionary.gameObject);
            else
                dictionary.gameObject.SetActive(false);
        }
    }
}
