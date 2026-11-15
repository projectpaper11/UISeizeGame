using System.Collections.Generic;
using System.Linq;
using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.PresentActions;
using _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects;
using _00_WorkFolder.PAP._02_Scripts.SO;
using _00_WorkFolder.PAP._02_Scripts.Unit;
using MoreMountains.Feedbacks;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.StatusEffects.EffectData
{
    [CreateAssetMenu(fileName = "FusionYan", menuName = "StatusEffects/FusionYan", order = 0)]
    public class FusionYan : AbstractStatusSO
    {
        [SerializeField] UnitDataSO targetUnitData;
        [SerializeField] UnitDataSO spawnUnitData;
        [SerializeField] private MMF_Player feedbackPlayer;
        public override string GetDescription(StatusInstance inst) => $"이치에 맞게 흘러간다.\n\n만일 합일을 모두 쌓으면...";
        public override string DefaultDescription() => $"이치에 맞게 흘러간다.\n\n만일 합일을 모두 쌓으면...";

        public override void OnStackChanged(StatusContext ctx)
        {
            base.OnStackChanged(ctx);
            if (ctx.Instance.Stacks < 3) return;
            List<Unit.Unit> targets = TurnManager.Instance.GetUnits(ctx.Owner.CurrentTeam, true).Where(x => x.Data == targetUnitData).ToList();
            if (targets.Count > 0)
            {
                foreach (Unit.Unit target in TurnManager.Instance.GetUnits(ctx.Owner.CurrentTeam, true))
                {
                    TurnManager.Instance.CleanupUnit(target);
                }
                // 같은 팀에 쓰러져 남아 있던 유닛 카드도 합체할 때 같이 치운다
                TurnManager.Instance.CleanupDeadUnits(ctx.Owner.CurrentTeam);
                Unit.Unit unit = BattleSetup.Instance.CreateUnit(spawnUnitData, ctx.Owner.CurrentTeam);
                UnitView view = SequenceManager.Instance.UnitViews[unit];
                SequenceManager.Instance.Append(new FeedbackAction(feedbackPlayer, view.transform.position, Quaternion.identity));

            }
        }
    }
}