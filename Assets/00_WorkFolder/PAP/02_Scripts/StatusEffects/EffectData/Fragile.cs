using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using UnityEngine;
using Scriptables.Styles;
using Scriptables.Animations.Appearances.Built_in;

namespace _00_WorkFolder.PAP._02_Scripts.StatusEffects.EffectData
{
    [CreateAssetMenu(fileName = "Fragile", menuName = "StatusEffects/Fragile", order = 0)]
    public class Fragile : AbstractStatusSO
    {
        public override void ModifierTakeDamage(StatusContext ctx, int currentDamage, out int damage)
        {
            damage = currentDamage + ctx.Instance.Stacks;
        }

        public override string GetDescription(StatusInstance inst) => $"피격시 받는 피해량 +{inst.Stacks}";
        public override string DefaultDescription() => $"피격시 받는 피해량 +(스택)";

    }
}