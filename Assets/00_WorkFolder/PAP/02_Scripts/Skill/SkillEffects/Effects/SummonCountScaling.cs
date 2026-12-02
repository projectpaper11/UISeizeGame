using System;
using System.Linq;
using _00_WorkFolder.PAP._02_Scripts.StatusEffects;
namespace _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects
{
    [Serializable]
    public class SummonCountScaling : AbstractSkillEffect
    {
        public AbstractStatusSO targetStatus;
        public int addCount = 2;
        public override bool Apply(EffectContext context)
        {
            int count = SummonUnitEffect.GetLivingAlliedSummons(context.caster).Count();
            return count == 0 || new StatusEffect { targetStatus = targetStatus, addCount = count * addCount }.Apply(context);
        }
    }
}
