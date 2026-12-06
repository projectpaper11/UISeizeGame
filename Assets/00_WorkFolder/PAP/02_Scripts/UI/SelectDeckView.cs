using System;
using _00_WorkFolder.PAP._02_Scripts.SO;
using _00_WorkFolder.PAP._02_Scripts.StatusEffects.SO;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _00_WorkFolder.PAP._02_Scripts.UI
{
    // 선택씬에서 내 스킬·패시브를 전투 UI와 같은 모양으로 보여 주고, 클릭하면 설명을 띄운다
    public class SelectDeckView : MonoBehaviour
    {
        private const float FadeDuration = 0.2f;
        private const float DetailDuration = 0.25f;

        [Serializable]
        private class SkillSlot
        {
            public Button button;
            public TextMeshProUGUI nameText;
            public TextMeshProUGUI costText;
        }

        [Serializable]
        private class PassiveSlot
        {
            public Button button;
            public Image portrait;
            public TextMeshProUGUI nameText;
        }

        // 전투 강탈 사슬과 같은 모양: 온전(2) / 금 감(1) / 끊어짐(0)
        [Serializable]
        private class ChainSlot
        {
            public GameObject root;
            public GameObject full;
            public GameObject half;
            public GameObject spent;
        }

        [SerializeField] private CurrentGameDataSO gameData;
        [SerializeField] private Button openButton;
        [SerializeField] private Button closeButton;
        [SerializeField] private CanvasGroup panel;
        [SerializeField] private TextMeshProUGUI statText;

        [Header("목록")]
        [SerializeField] private SkillSlot[] skillSlots;
        [SerializeField] private PassiveSlot[] passiveSlots;

        [Header("잔여 사슬")]
        [SerializeField] private ChainSlot[] chainSlots;

        [Header("스킬 설명 (전투 하단 설명 바)")]
        [SerializeField] private CanvasGroup skillDetail;
        [SerializeField] private TextMeshProUGUI skillName;
        [SerializeField] private TextMeshProUGUI skillDescription;
        [SerializeField] private TextMeshProUGUI skillCost;
        [SerializeField] private Image cooldownIcon;
        [SerializeField] private TextMeshProUGUI cooldownText;

        [Header("패시브 설명 (전투 패시브 상세 패널)")]
        [SerializeField] private CanvasGroup passiveDetail;
        [SerializeField] private Image passivePortrait;
        [SerializeField] private TextMeshProUGUI passiveName;
        [SerializeField] private TextMeshProUGUI passiveDescription;

        private UnitDataSO _unit;

        private void Awake()
        {
            panel.alpha = 0f;
            panel.gameObject.SetActive(false);
            openButton.onClick.AddListener(Open);
            closeButton.onClick.AddListener(Close);

            for (int i = 0; i < skillSlots.Length; i++)
            {
                int index = i;
                skillSlots[i].button.onClick.AddListener(() => ShowSkill(index));
            }
            for (int i = 0; i < passiveSlots.Length; i++)
            {
                int index = i;
                passiveSlots[i].button.onClick.AddListener(() => ShowPassive(index));
            }
        }

        private void OnDestroy()
        {
            panel.DOKill();
            skillDetail.DOKill();
            passiveDetail.DOKill();
        }

        private void Open()
        {
            _unit = gameData.PlayerUnitList is { Count: > 0 } ? gameData.PlayerUnitList[0] : null;
            Seize.Audio.SeizeAudio.Instance?.PlayWindowOpen();
            Refresh();
            HideDetail(skillDetail);
            HideDetail(passiveDetail);
            panel.gameObject.SetActive(true);
            panel.DOKill();
            panel.DOFade(1f, FadeDuration).ToUniTask().Forget();
        }

        private void Close()
        {
            Seize.Audio.SeizeAudio.Instance?.PlayWindowClose();
            panel.DOKill();
            panel.DOFade(0f, FadeDuration)
                .OnComplete(() => panel.gameObject.SetActive(false))
                .ToUniTask().Forget();
        }

        private void Refresh()
        {
            RefreshChains();

            if (!_unit)
            {
                statText.SetText("아직 덱이 없습니다.");
                foreach (SkillSlot slot in skillSlots) slot.button.gameObject.SetActive(false);
                foreach (PassiveSlot slot in passiveSlots) slot.button.gameObject.SetActive(false);
                return;
            }

            var seized = gameData.GetSeizedStats(_unit);
            statText.SetText($"체력 {_unit.health + seized.health}     공격력 {_unit.damage + seized.damage}     최대 마나 {_unit.cost}");

            for (int i = 0; i < skillSlots.Length; i++)
            {
                SkillDataSO skill = i < _unit.skillDatas.Count ? _unit.skillDatas[i] : null;
                skillSlots[i].button.gameObject.SetActive(skill);
                if (!skill) continue;
                skillSlots[i].nameText.SetText(skill.skillName);
                skillSlots[i].costText.SetText(skill.Cost.ToString());
            }

            for (int i = 0; i < passiveSlots.Length; i++)
            {
                PassiveDataSO passive = i < _unit.passiveDatas.Count ? _unit.passiveDatas[i] : null;
                passiveSlots[i].button.gameObject.SetActive(passive);
                if (!passive) continue;
                passiveSlots[i].nameText.SetText(passive.PassiveName);
                passiveSlots[i].portrait.sprite = passive.Portrait;
                passiveSlots[i].portrait.enabled = passive.Portrait;
            }
        }

        // 사슬 수(3개, 해금 시 4개)만큼만 보여 주고 각 사슬의 남은 상태를 표시한다
        private void RefreshChains()
        {
            int[] chains = gameData.currentChainCount;
            for (int i = 0; i < chainSlots.Length; i++)
            {
                bool exists = i < chains.Length;
                chainSlots[i].root.SetActive(exists);
                if (!exists) continue;
                chainSlots[i].full.SetActive(chains[i] == 2);
                chainSlots[i].half.SetActive(chains[i] == 1);
                chainSlots[i].spent.SetActive(chains[i] <= 0);
            }
        }

        private void ShowSkill(int index)
        {
            if (!_unit || index >= _unit.skillDatas.Count) return;
            Seize.Audio.SeizeAudio.Instance?.PlayUiClick();
            SkillDataSO skill = _unit.skillDatas[index];
            skillName.SetText(skill.skillName);
            skillDescription.SetText(skill.skillDescription);
            skillCost.SetText(skill.Cost.ToString());
            bool hasCooldown = skill.skillCooldown > 0;
            cooldownIcon.color = hasCooldown ? Color.white : Color.clear;
            cooldownText.SetText(hasCooldown ? skill.skillCooldown.ToString() : "");
            RevealDetail(skillDetail);
        }

        private void ShowPassive(int index)
        {
            if (!_unit || index >= _unit.passiveDatas.Count) return;
            Seize.Audio.SeizeAudio.Instance?.PlayUiClick();
            PassiveDataSO passive = _unit.passiveDatas[index];
            passivePortrait.sprite = passive.Portrait;
            passivePortrait.enabled = passive.Portrait;
            passiveName.SetText(passive.PassiveName);
            passiveDescription.SetText(passive.Description);
            RevealDetail(passiveDetail);
        }

        private static void RevealDetail(CanvasGroup detail)
        {
            detail.DOKill();
            detail.gameObject.SetActive(true);
            detail.alpha = 0f;
            detail.DOFade(1f, DetailDuration).ToUniTask().Forget();
        }

        private static void HideDetail(CanvasGroup detail)
        {
            detail.DOKill();
            detail.alpha = 0f;
            detail.gameObject.SetActive(false);
        }
    }
}
