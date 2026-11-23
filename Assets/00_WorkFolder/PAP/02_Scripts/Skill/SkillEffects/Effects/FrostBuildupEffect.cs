using System;

namespace _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects
{
    [Serializable]
    public class FrostBuildupEffect : StatusEffect
    {
        private const int BuildupLimit = 5;

        public override bool Apply(EffectContext context)
        {
            var target = context.target;
            if (context.caster.Health <= 0 || target == null || target.Health <= 0 || target.IsDead)
                return true;

            var frost = target.StatusInstances.Find(status => status.Data == targetStatus);
            if (frost != null && frost.Stacks > 0 && frost.Stacks < BuildupLimit)
                base.Apply(context);

            return true;
        }
    }
}
