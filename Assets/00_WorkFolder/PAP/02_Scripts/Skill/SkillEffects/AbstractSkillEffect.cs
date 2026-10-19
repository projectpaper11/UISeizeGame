using System;

namespace _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects
{
    [Serializable]
    public abstract class AbstractSkillEffect
    {
        public abstract void Apply(EffectContext effectContext);
    }
}