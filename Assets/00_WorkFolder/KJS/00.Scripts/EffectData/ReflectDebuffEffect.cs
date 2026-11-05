using System;
using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.PresentActions;

namespace _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects
{
    [Serializable]
    public class ReflectDebuffEffect : AbstractSkillEffect
    {
        public override bool Apply(EffectContext ctx)
        {
            var status = ctx.statusEffect?.Data;
            if (ctx.isReflection || status == null || !status.IsDebuff ||
                ctx.target == null || ctx.target.CurrentTeam == ctx.caster.CurrentTeam) return false;

            ctx.target.AddStatusInstance(status, 1, ctx.caster, isReflection: true);
            SequenceManager.Instance.
                Append(new RefreshStatusAction(SequenceManager.Instance.UnitViews[ctx.target].StatusFrameView, ctx.target.StatusInstances));
            return true;
        }
    }
}
