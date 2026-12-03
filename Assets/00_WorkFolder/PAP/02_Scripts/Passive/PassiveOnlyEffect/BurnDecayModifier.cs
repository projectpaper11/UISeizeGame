using System;
using System.Linq;
using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects;
namespace _00_WorkFolder.PAP._02_Scripts.Passive.PassiveOnlyEffect
{
    [Serializable]
    public class BurnDecayModifier : AbstractSkillEffect
    {
        private const int NormalDivisor = 2;
        private const int ReducedDivisor = 4;
        public override bool Apply(EffectContext context) => true;
        public static int GetConsumption(Unit.Unit owner, int stacks)
        {
            var turn = TurnManager.Instance;
            bool reduced = turn && turn.GetUnits(owner.CurrentTeam, false).Any(unit => unit.Health > 0 && !unit.IsDead &&
                unit.PassiveInstances.Any(passive => passive.enableValue && passive.data.dataTrigger.Any(trigger =>
                    trigger.Effects.Any(effect => effect is BurnDecayModifier))));
            return stacks / (reduced ? ReducedDivisor : NormalDivisor);
        }
    }
}
