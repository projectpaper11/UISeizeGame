using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.StatusEffects.EffectData
{
    [CreateAssetMenu(fileName = "Invincibility", menuName = "StatusEffects/Invincibility", order = 0)]
    public class Invincibility : AbstractStatusSO
    {
        public override void OnHit(StatusContext ctx)
        {
            if (ctx.Owner.Health <= 0)
            {
                ctx.Owner.TakeHeal(1,new EffectContext());
                SequenceManager.Instance.UnitViews[ctx.Owner].DrawHealth(ctx.Owner.Health);
                ctx.Owner.AddStatusInstance(ctx.Instance.Data, -1);
                if (ctx.Instance.Stacks <= 0)
                    ctx.Owner.RemoveStatusInstance(ctx.Instance);
            }
        }

        public override string GetDescription(StatusInstance inst) => $"피격 시 체력이 0이 되지 않음, 스택 1 잃음";
        public override string DefaultDescription() => $"피격 시 체력이 0이 되지 않음, 스택 1 잃음";

    }
}