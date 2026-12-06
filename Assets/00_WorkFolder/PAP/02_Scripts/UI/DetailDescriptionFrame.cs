using _00_WorkFolder.PAP._02_Scripts.Skill;
using _00_WorkFolder.PAP._02_Scripts.SO;
using _00_WorkFolder.PAP._02_Scripts.StatusEffects;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace _00_WorkFolder.PAP._02_Scripts.UI
{
    public class DetailDescriptionFrame : MonoBehaviour
    {
        [SerializeField] private PassiveDescriptionClick clickDescription;
        [SerializeField] private StatusEffectDescriptionList statusList;
        [SerializeField] private CanvasGroup group;
        [SerializeField] private Image profile;
        [SerializeField] private TextMeshProUGUI nameText;
        [SerializeField] private TextMeshProUGUI descriptionText;
        private readonly Vector3[] corners = new Vector3[4];

        public void EnableDescription()
        {
            clickDescription.OnLinkClicked += HandleLinkClicked;
        }

        public void DisableDescription()
        {
            clickDescription.OnLinkClicked -= HandleLinkClicked;
            HidePanel();
        }

        private void ShowPanel(AbstractStatusSO data)
        {
            Vector3 mousePos = Camera.main!.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            mousePos.z = 0;
            transform.position = mousePos + new Vector3(-0.25f,0.25f,0);
            ShowContent(data);
        }

        private void ShowContent(AbstractStatusSO data)
        {
            profile.sprite = data.EffectIcon;
            nameText.SetText(data.EffectName);
            descriptionText.SetText(data.DefaultDescription());
            group.DOKill();
            group.DOFade(1f, 0.1f).SetUpdate(true).SetLink(gameObject);
        }

        public void HidePanel()
        {
            group.DOKill();
            group.DOFade(0f, 0.1f).SetUpdate(true).SetLink(gameObject);
        }

        public void ClearPanel()
        {
            group.DOKill();
            group.alpha = 0f;
        }

        public void ShowLinkedStatus(string linkId, Vector2 screenPosition, Camera eventCamera)
        {
            var data = FindStatus(linkId);
            if (data == null)
            {
                HidePanel();
                return;
            }

            var canvas = group.GetComponentInParent<Canvas>();
            if (canvas == null || canvas.rootCanvas.transform is not RectTransform canvasRect ||
                !RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, screenPosition, eventCamera, out var position))
                return;

            var rect = (RectTransform)transform;
            ShowContent(data);
            LayoutRebuilder.ForceRebuildLayoutImmediate(rect);
            rect.position = canvasRect.TransformPoint(position + new Vector2(16f, -16f));
            rect.GetWorldCorners(corners);
            Vector2 min = canvasRect.InverseTransformPoint(corners[0]);
            Vector2 max = canvasRect.InverseTransformPoint(corners[2]);
            Rect bounds = canvasRect.rect;
            Vector2 correction = Vector2.Min(Vector2.zero, bounds.max - max) +
                                 Vector2.Max(Vector2.zero, bounds.min - min);
            rect.position += canvasRect.TransformVector(correction);
        }

        private AbstractStatusSO FindStatus(string linkId)
        {
            if (string.IsNullOrEmpty(linkId) || statusList == null || statusList.StatusEffectDictionary == null)
                return null;

            foreach (StatusEffectDict dict in statusList.StatusEffectDictionary)
                if (dict != null && dict.Key == linkId)
                    return dict.Effect;

            return null;
        }

        private void HandleLinkClicked(string linkId, string text)
        {
            var data = FindStatus(linkId);
            if (data != null)
                ShowPanel(data);
            else if (linkId == null && text == null)
                HidePanel();
        }
    }
}
