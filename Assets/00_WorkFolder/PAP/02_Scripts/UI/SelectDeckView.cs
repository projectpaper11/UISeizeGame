using System.Text;
using _00_WorkFolder.PAP._02_Scripts.SO;
using _00_WorkFolder.PAP._02_Scripts.StatusEffects.SO;
using DG.Tweening;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _00_WorkFolder.PAP._02_Scripts.UI
{
    // 선택씬에서 지금 내 캐릭터가 가진 스탯·스킬·패시브를 보여 준다
    public class SelectDeckView : MonoBehaviour
    {
        private const float FadeDuration = 0.2f;

        [SerializeField] private CurrentGameDataSO gameData;
        [SerializeField] private Button openButton;
        [SerializeField] private Button closeButton;
        [SerializeField] private CanvasGroup panel;
        [SerializeField] private ScrollRect scroll;
        [SerializeField] private TextMeshProUGUI bodyText;

        private void Awake()
        {
            panel.alpha = 0f;
            panel.gameObject.SetActive(false);
            openButton.onClick.AddListener(Open);
            closeButton.onClick.AddListener(Close);
        }

        private void OnDestroy() => panel.DOKill();

        private void Open()
        {
            bodyText.SetText(BuildText());
            panel.gameObject.SetActive(true);
            panel.DOKill();
            panel.DOFade(1f, FadeDuration).ToUniTask().Forget();
            scroll.verticalNormalizedPosition = 1f;
        }

        private void Close()
        {
            panel.DOKill();
            panel.DOFade(0f, FadeDuration)
                .OnComplete(() => panel.gameObject.SetActive(false))
                .ToUniTask().Forget();
        }

        private string BuildText()
        {
            if (gameData.PlayerUnitList == null || gameData.PlayerUnitList.Count == 0 || !gameData.PlayerUnitList[0])
                return "아직 덱이 없습니다.";

            UnitDataSO unit = gameData.PlayerUnitList[0];
            var seized = gameData.GetSeizedStats(unit);
            var sb = new StringBuilder();
            sb.AppendLine($"체력 {unit.health + seized.health}    공격력 {unit.damage + seized.damage}    최대 마나 {unit.cost}");
            sb.AppendLine();

            sb.AppendLine($"<size=115%><color=#F55>스킬</color></size>  <color=#AAAAAA>{unit.skillDatas.Count}</color>");
            foreach (SkillDataSO skill in unit.skillDatas)
            {
                if (!skill) continue;
                sb.AppendLine($"<b>{skill.skillName}</b>  <color=#AAAAAA><size=80%>마나 {skill.Cost} · 쿨타임 {skill.skillCooldown}</size></color>");
                sb.AppendLine($"<size=85%>{skill.skillDescription}</size>");
                sb.AppendLine();
            }

            sb.AppendLine($"<size=115%><color=#F55>패시브</color></size>  <color=#AAAAAA>{unit.passiveDatas.Count}</color>");
            foreach (PassiveDataSO passive in unit.passiveDatas)
            {
                if (!passive) continue;
                sb.AppendLine($"<b>{passive.PassiveName}</b>");
                sb.AppendLine($"<size=85%>{passive.Description}</size>");
                sb.AppendLine();
            }
            return sb.ToString();
        }
    }
}
