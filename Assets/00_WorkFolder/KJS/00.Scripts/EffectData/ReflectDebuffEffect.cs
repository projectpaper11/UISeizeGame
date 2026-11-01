using System;
using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.PresentActions;

namespace _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects
{
    [Serializable]
    public class ReflectDebuffEffect : AbstractSkillEffect
    {
        public override void Apply(EffectContext ctx)
        {
            var received = ctx.PassiveEvent;
            if (received.IsReflection || received.AppliedStatus == null || !received.AppliedStatus.IsDeBuff ||
                ctx.target == null || ctx.target.CurrentTeam == ctx.caster.CurrentTeam) return;

            ctx.target.AddStatusInstance(received.AppliedStatus, 1, ctx.caster, isReflection: true);
            var sequence = SequenceManager.Instance;
            sequence.Append(new RefreshStatusAction(sequence.UnitViews[ctx.target].StatusFrameView, ctx.target.StatusInstances));
        }
    }
}
