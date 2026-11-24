using System.Collections.Generic;
using System.Linq;
using _00_WorkFolder.PAP._02_Scripts.SO;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _00_WorkFolder.KJS._00.Scripts.Dictionary
{
    public sealed class MonsterPanelView : MonoBehaviour
    {
        [SerializeField] private Image profile;
        [SerializeField] private Image profileShadow;
        [SerializeField] private TextMeshProUGUI monsterName;
        [SerializeField] private TextMeshProUGUI passiveList;
        [SerializeField] private TextMeshProUGUI skillList;
        [SerializeField] private TextMeshProUGUI description;
        [SerializeField] private Material entranceParticleMaterial;

        private TextMeshProUGUI[] textFields;
        private Vector2[] textPositions;
        private Vector2 profilePosition;
        private Quaternion profileRotation;
        private DictionaryHoverBurst entranceBurst;
        private Sequence motion;
        private int lastShadowColor = -1;

        private void Awake()
        {
            textFields = new[] { monsterName, passiveList, skillList, description };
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

            motion = AnimateProfile(portrait).OnKill(() => motion = null);
            var text = new[]
            {
                monster.unitName,
                FormatList("패시브 종류", monster.passiveDatas?.Where(p => p != null).Select(p => p.PassiveName)),
                FormatList("스킬 종류", monster.skillDatas?.Where(s => s != null).Select(s => s.skillName)),
                monster.behindDescription
            };

            for (int i = 0; i < textFields.Length; i++)
            {
                var field = textFields[i];
                if (field == null)
                    continue;

                field.text = text[i] ?? string.Empty;
                DictionaryPanelReveal.Insert(motion, field, textPositions[i], i);
            }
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
            DictionaryPreviewEntrance.TintShadow(profileShadow, ref lastShadowColor);
            return DictionaryPreviewEntrance.Play(profileShadow, profile, (RectTransform)transform, entranceBurst,
                tilt: 5f, shadowOpacity: 0.42f, fromLeft: true);
        }

        private static string FormatList(string heading, IEnumerable<string> names)
        {
            var items = names == null ? string.Empty : string.Join("\n- ", names.Where(n => !string.IsNullOrWhiteSpace(n)));
            return heading + "\n- " + (items.Length > 0 ? items : "없음");
        }

        private void OnDisable()
        {
            motion?.Kill();
            ResetPositions();
        }

        private void ResetPositions()
        {
            entranceBurst?.Clear();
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
