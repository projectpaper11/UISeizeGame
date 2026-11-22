using System;
using _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects;

namespace _00_WorkFolder.PAP._02_Scripts.Passive.PassiveOnlyEffect
{
    [Serializable]
    public class AttackMissChance : AbstractSkillEffect
    {
        [UnityEngine.Range(0, 100)] public int percent = 50;

        public override bool Apply(EffectContext context) => true;
        public override bool RollAttackMiss() => UnityEngine.Random.Range(0, 100) < percent;
    }
}
