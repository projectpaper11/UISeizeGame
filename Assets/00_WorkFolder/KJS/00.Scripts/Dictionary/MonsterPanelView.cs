using System;
using System.Collections.Generic;
using _00_WorkFolder.PAP._02_Scripts.SO;
using _00_WorkFolder.PAP._02_Scripts.UI;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using _00_WorkFolder.PAP._02_Scripts.StatusEffects.SO;

namespace _00_WorkFolder.KJS._00.Scripts.Dictionary
{
    public sealed class MonsterPanelView : MonoBehaviour
    {
        [SerializeField] private Image profile;
        [SerializeField] private Image profileShadow;
        [SerializeField] private TextMeshProUGUI monsterName;
        [SerializeField] private TextMeshProUGUI passiveHeading;
        [SerializeField] private ScrollRect passiveScroll;
        [SerializeField] private TextMeshProUGUI passiveEntryTemplate;
        [SerializeField] private TextMeshProUGUI skillHeading;
        [SerializeField] private ScrollRect skillScroll;
        [SerializeField] private TextMeshProUGUI skillEntryTemplate;
        [SerializeField] private TextMeshProUGUI description;
        [SerializeField] private Material entranceParticleMaterial;
        [SerializeField] private CanvasGroup passiveDetails;
        [SerializeField] private Image passiveImage;
        [SerializeField] private TextMeshProUGUI passiveDescription;
        [SerializeField] private CanvasGroup skillDetails;
        [SerializeField] private TextMeshProUGUI skillName;
        [SerializeField] private TextMeshProUGUI skillDescription;
        [SerializeField] private DetailDescriptionFrame statusTooltip;

        private TextMeshProUGUI[] textFields;
        private Vector2[] textPositions;
        private RectTransform panelRect;
        private Vector2 panelPosition;
        private Tween exitMotion;
        private Vector2 profilePosition;
        private Quaternion profileRotation;
        private DictionaryHoverBurst entranceBurst;
        private Sequence motion;
        private readonly List<TextMeshProUGUI> entries = new List<TextMeshProUGUI>();
        private CanvasGroup visibleDetails;
        private Vector2 detailsPosition;
        private Sequence detailMotion;

        private void Awake()
        {
            panelRect = (RectTransform)transform;
            panelPosition = panelRect.anchoredPosition;
            textFields = new[] { monsterName, passiveHeading, skillHeading, description };
            BindStatusLinks(passiveDescription);
            BindStatusLinks(skillDescription);
            textPositions = new Vector2[textFields.Length];
            for (int i = 0; i < textFields.Length; i++)
                if (textFields[i] != null)
                    textPositions[i] = textFields[i].rectTransform.anchoredPosition;

            if (profileShadow != null)
            {
                var rect = profileShadow.rectTransform;
                profilePosition = rect.anchoredPosition;
                profileRotation = rect.localRotation;
                if (entranceParticleMaterial != null)
                    entranceBurst = new DictionaryHoverBurst(rect, entranceParticleMaterial, mirrorHorizontally: true);
            }
        }

        internal void Show(UnitDataSO monster, Sprite portrait)
        {
            gameObject.SetActive(true);
            motion?.Kill();
            ResetPositions();
            HideDetails();
            ClearEntries();

            if (monsterName != null)
                monsterName.text = monster.unitName ?? string.Empty;
            if (description != null)
                description.text = monster.behindDescription ?? string.Empty;
            ResetScroll(passiveScroll);
            ResetScroll(skillScroll);

            motion = AnimateProfile(portrait).OnKill(() => motion = null);
            for (int i = 0; i < textFields.Length; i++)
            {
                var field = textFields[i];
                if (field != null)
                    DictionaryPanelReveal.Insert(motion, field, textPositions[i], i);
            }

            PopulateEntries(passiveEntryTemplate, monster.passiveDatas, passive => passive.PassiveName, ShowPassiveDetails, 0.095f);
            PopulateEntries(skillEntryTemplate, monster.skillDatas, skill => skill.skillName, ShowSkillDetails, 0.15f);
            AnimateDescription();
        }

        public void Close()
        {
            if (!isActiveAndEnabled || exitMotion != null)
                return;

            Seize.Audio.SeizeAudio.Instance?.PlayWindowClose();
            statusTooltip?.ClearPanel();
            var viewport = (RectTransform)panelRect.parent;
            float exitX = DictionaryPreviewEntrance.OffscreenPosition(panelRect, viewport, fromLeft: true).x;
            exitMotion = panelRect.DOAnchorPosX(exitX, 0.34f)
                .SetEase(Ease.InOutCubic)
                .SetUpdate(true)
                .OnComplete(() =>
                {
                    exitMotion = null;
                    gameObject.SetActive(false);
                })
                .OnKill(() => exitMotion = null);
        }

        private void BindStatusLinks(TextMeshProUGUI text)
        {
            if (statusTooltip != null && text != null && text.TryGetComponent<PassiveDescriptionClick>(out var links))
                links.OnLinkClickedAt += ShowStatusTooltip;
        }

        private void ShowStatusTooltip(string linkId, Vector2 screenPosition, Camera eventCamera)
        {
            if (visibleDetails != null && exitMotion == null)
                statusTooltip.ShowLinkedStatus(linkId, screenPosition, eventCamera);
        }

        private static void ResetScroll(ScrollRect scroll)
        {
            if (scroll == null || scroll.content == null)
                return;

            scroll.StopMovement();
            scroll.content.anchoredPosition = Vector2.zero;
        }

        private void PopulateEntries<T>(TextMeshProUGUI template, IEnumerable<T> data, Func<T, string> getName,
            Action<T> showDetails, float delay) where T : ScriptableObject
        {
            if (template == null)
                return;

            int previousCount = entries.Count;
            if (data != null)
            {
                foreach (var entry in data)
                {
                    if (entry == null)
                        continue;

                    string entryName = getName(entry);
                    if (string.IsNullOrWhiteSpace(entryName))
                        continue;

                    CreateEntry(template, entryName, delay, () => showDetails(entry));
                }
            }

            if (entries.Count == previousCount)
                CreateEntry(template, "없음", delay, null);
        }

        private void CreateEntry(TextMeshProUGUI template, string entryName, float delay, UnityAction onClick)
        {
            var row = Instantiate(template, template.transform.parent, false);
            row.gameObject.name = entryName;
            row.text = onClick != null ? $"- <u>{entryName}</u>" : $"- {entryName}";
            row.raycastTarget = onClick != null;

            if (onClick != null)
            {
                var button = row.gameObject.AddComponent<Button>();
                button.targetGraphic = row;
                button.navigation = new Navigation { mode = Navigation.Mode.None };

                var colors = button.colors;
                colors.highlightedColor = Color.grey;
                colors.pressedColor = Color.black;
                colors.fadeDuration = 0.1f;
                button.colors = colors;
                button.onClick.AddListener(onClick);
            }

            entries.Add(row);
            var color = row.color;
            float opacity = color.a;
            color.a = 0f;
            row.color = color;
            row.gameObject.SetActive(true);
            motion.Insert(delay, row.DOFade(opacity, 0.18f));
        }

        private void ClearEntries()
        {
            foreach (var row in entries)
            {
                if (row == null)
                    continue;

                row.gameObject.SetActive(false);
                Destroy(row.gameObject);
            }

            entries.Clear();
        }

        private void AnimateDescription()
        {
            if (description == null || string.IsNullOrEmpty(description.text))
                return;

            description.ForceMeshUpdate();
            int characterCount = description.textInfo.characterCount;
            if (characterCount == 0)
                return;

            description.maxVisibleCharacters = 0;
            float duration = Mathf.Min(characterCount / 60f, 1.4f);
            motion.Insert(0.25f, DOTween.To(() => description.maxVisibleCharacters,
                count => description.maxVisibleCharacters = count, characterCount, duration).SetEase(Ease.Linear));
        }

        private void ShowPassiveDetails(PassiveDataSO passive)
        {
            if (exitMotion != null || passiveDetails == null)
                return;

            passiveImage.sprite = passive.Portrait;
            passiveImage.enabled = passive.Portrait != null;
            passiveDescription.text = passive.Description;
            RevealDetails(passiveDetails);
        }

        private void ShowSkillDetails(SkillDataSO skill)
        {
            if (exitMotion != null || skillDetails == null)
                return;

            skillName.text = skill.skillName;
            skillDescription.text = skill.skillDescription;
            RevealDetails(skillDetails);
        }

        private void RevealDetails(CanvasGroup details)
        {
            HideDetails();
            visibleDetails = details;
            var rect = (RectTransform)details.transform;
            detailsPosition = rect.anchoredPosition;
            rect.anchoredPosition = detailsPosition + Vector2.up * 34f;
            details.alpha = 0f;
            details.gameObject.SetActive(true);

            detailMotion = DOTween.Sequence().SetUpdate(true)
                .Append(rect.DOAnchorPos(detailsPosition, 0.24f).SetEase(Ease.OutCubic))
                .Join(details.DOFade(1f, 0.18f))
                .OnKill(() => detailMotion = null);
        }

        private void HideDetails()
        {
            statusTooltip?.ClearPanel();
            detailMotion?.Kill();
            if (visibleDetails == null)
                return;

            ((RectTransform)visibleDetails.transform).anchoredPosition = detailsPosition;
            visibleDetails.gameObject.SetActive(false);
            visibleDetails = null;
        }

        private Sequence AnimateProfile(Sprite portrait)
        {
            if (profile == null)
                return DOTween.Sequence().SetUpdate(true);

            profile.sprite = portrait;
            profile.enabled = portrait != null;
            if (profileShadow != null)
            {
                profileShadow.sprite = portrait;
                profileShadow.enabled = portrait != null;
            }
            if (portrait == null || profileShadow == null)
                return DOTween.Sequence().SetUpdate(true);

            var color = profile.color;
            color.a = 0f;
            profile.color = color;
            color = profileShadow.color;
            color.a = 0f;
            profileShadow.color = color;
            return DictionaryPreviewEntrance.Play(profileShadow, profile, (RectTransform)transform, entranceBurst,
                tilt: 5f, shadowOpacity: 0.42f, fromLeft: true);
        }

        private void OnDisable()
        {
            motion?.Kill();
            HideDetails();
            ClearEntries();
            ResetPositions();
        }

        private void ResetPositions()
        {
            exitMotion?.Kill();
            panelRect.anchoredPosition = panelPosition;
            entranceBurst?.Clear();
            if (description != null)
                description.maxVisibleCharacters = int.MaxValue;

            if (profileShadow != null)
            {
                profileShadow.rectTransform.anchoredPosition = profilePosition;
                profileShadow.rectTransform.localRotation = profileRotation;
            }
            for (int i = 0; i < textFields.Length; i++)
                if (textFields[i] != null)
                    textFields[i].rectTransform.anchoredPosition = textPositions[i];
        }
    }
}
