using System;
using _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects;
using _00_WorkFolder.PAP._02_Scripts.SO;
using _00_WorkFolder.PAP._02_Scripts.StatusEffects.SO;

namespace _00_WorkFolder.PAP._02_Scripts.Passive.PassiveOnlyEffect
{
    [Serializable]
    public class RepeatSkillEffect : AbstractSkillEffect
    {
        public SkillDataSO excludedSkill;

        public override bool Apply(EffectContext effectContext)
        {
            var skillUse = effectContext.skillUse;
            return skillUse != null && skillUse.SkillData != excludedSkill && skillUse.TryRepeat();
        }
    }
}
