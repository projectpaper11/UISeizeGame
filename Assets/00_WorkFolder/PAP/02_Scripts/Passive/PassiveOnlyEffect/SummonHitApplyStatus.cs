using System;
using _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects;
using _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects;
using _00_WorkFolder.PAP._02_Scripts.StatusEffects;
namespace _00_WorkFolder.PAP._02_Scripts.Passive.PassiveOnlyEffect
{
    [Serializable]
    public class SummonHitApplyStatus : AbstractSkillEffect
    {
        public AbstractStatusSO targetStatus;
        public int addCount = 1;
        public override bool Apply(EffectContext context) =>
            new StatusEffect { targetStatus = targetStatus, addCount = addCount }.Apply(context);
    }
}
