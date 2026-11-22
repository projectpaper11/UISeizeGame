using System;
using _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects;
using _00_WorkFolder.PAP._02_Scripts.StatusEffects;

namespace _00_WorkFolder.PAP._02_Scripts.Passive.PassiveOnlyEffect
{
    [Serializable]
    public class RequireStatusEffect : AbstractSkillEffect
    {
        public AbstractStatusSO targetEffect;
        public int amount = 1;
        public bool checkCaster;
        public bool exactAmount;

        public override bool Apply(EffectContext effectContext)
        {
            var unit = checkCaster ? effectContext.caster : effectContext.target;
            StatusInstance instance = unit.StatusInstances.Find(status => status.Data == targetEffect);
            return instance != null && (exactAmount ? instance.Stacks == amount : instance.Stacks >= amount);
        }
    }
}