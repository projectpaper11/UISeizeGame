using _00_WorkFolder.PAP._02_Scripts.Effect;
using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.PresentActions;
using _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects;
using _00_WorkFolder.PAP._02_Scripts.SO;
using MoreMountains.Feedbacks;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.StatusEffects.EffectData
{
    [CreateAssetMenu(fileName = "Fate", menuName = "StatusEffects/Fate", order = 0)]
    public class Fate : AbstractStatusSO
    {
        [SerializeField] UnitDataSO targetData;
        [SerializeField] MMF_Player effectPrefab;
        public override void OnTakeDamage(StatusContext ctx)
        {
            if (ctx.Owner.Health <= 0)
            {
                int health = ctx.Owner.TakeHeal(1, new EffectContext());
                DrawHealthAction drawAction = new DrawHealthAction(SequenceManager.Instance.UnitViews[ctx.Owner], health);
                SequenceManager.Instance.Append(drawAction);
            }
        }

        public override void OnTurnEnd(StatusContext ctx)
        {
            if (ctx.Owner.Health == 1)
            {
                SequenceManager.Instance.UnitViews[ctx.Owner].Vanish(() => TurnManager.Instance.CleanupUnit(ctx.Owner));
                MMF_Player effect = Instantiate(effectPrefab, SequenceManager.Instance.UnitViews[ctx.Owner].transform.position, Quaternion.identity);
                effect.PlayFeedbacks();
                MapManager.Instance.EffectOpenBackground();
                BattleSetup.Instance.CreateBoss(targetData, Team.Enemy);
            }
        }

        public override string GetDescription(StatusInstance inst) => $"체력이 0이 되지 않음";
        public override string DefaultDescription() => $"체력이 0이 되지 않음";

    }
}