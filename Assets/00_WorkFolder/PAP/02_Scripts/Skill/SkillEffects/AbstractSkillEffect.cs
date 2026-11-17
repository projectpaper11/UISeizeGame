using System;
using _00_WorkFolder.PAP._02_Scripts.Passive;

namespace _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects
{
    [Serializable]
    public abstract class AbstractSkillEffect
    {
        public virtual bool CanUse(Unit.Unit caster) => true;

        public abstract bool Apply(EffectContext effectContext);

        public virtual bool RollAttackMiss() => false;

        public virtual void ApplyModifier(PassiveContext passiveContext, int currentDamage, out int damage)
        {
            damage = currentDamage;
        }
        
        public virtual void ApplyTakeModifier(PassiveContext passiveContext, int currentDamage, out int damage)
        {
            damage = currentDamage;
        }
    }
}