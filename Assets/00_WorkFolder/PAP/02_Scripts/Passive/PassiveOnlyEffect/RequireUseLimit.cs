using System;
using _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects;

namespace _00_WorkFolder.PAP._02_Scripts.Passive.PassiveOnlyEffect
{
    [Serializable]
    public class RequireUseLimit : AbstractSkillEffect
    {
        public int limit = 2;

        public override bool Apply(EffectContext effectContext)
        {
            PassiveInstance instance = effectContext.passiveInstance;
            if (instance == null || instance.useCount >= limit)
                return false;
            instance.useCount++;
            return true;
        }
    }
}
