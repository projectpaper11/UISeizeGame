using System;
using System.Linq;

namespace _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects
{
    [Serializable]
    public class AlliedSummonStatusEffect : StatusEffect
    {
        public override bool Apply(EffectContext context)
        {
            foreach (var summon in SummonUnitEffect.GetLivingAlliedSummons(context.caster).ToList())
            {
                context.target = summon;
                base.Apply(context);
            }

            return true;
        }
    }
}
