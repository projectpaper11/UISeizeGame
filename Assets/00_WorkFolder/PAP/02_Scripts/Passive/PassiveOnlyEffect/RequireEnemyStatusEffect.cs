using System;
using System.Linq;
using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects;
using _00_WorkFolder.PAP._02_Scripts.StatusEffects;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.Passive.PassiveOnlyEffect
{
    [Serializable]
    public class RequireEnemyStatusEffect : AbstractSkillEffect
    {
        public AbstractStatusSO targetStatus;
        [Min(1)] public int minimumStacks = 1;

        public override bool Apply(EffectContext context)
        {
            return targetStatus && TurnManager.Instance.GetUnits(context.caster.CurrentTeam, false).Any(enemy =>
                enemy.Health > 0 && !enemy.IsDead && enemy.StatusInstances.Exists(status =>
                    status.Data == targetStatus && status.Stacks >= minimumStacks));
        }
    }
}
