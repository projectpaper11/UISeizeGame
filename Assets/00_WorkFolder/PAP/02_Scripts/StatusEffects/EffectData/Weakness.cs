using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using UnityEngine;
using Scriptables.Styles;
using Scriptables.Animations.Appearances.Built_in;

namespace _00_WorkFolder.PAP._02_Scripts.StatusEffects.EffectData
{
    [CreateAssetMenu(fileName = "Weakness", menuName = "StatusEffects/Weakness", order = 0)]
    public class Weakness : AbstractStatusSO
    {
        public override void ModifierDamage(StatusContext ctx, int currentDamage, out int damage)
        {
            damage = Mathf.Max(0,currentDamage - ctx.Instance.Stacks);
        }

        public override string GetDescription(StatusInstance inst) => $"명중 시 입히는 피해량 -{inst.Stacks}";
        public override string DefaultDescription() => $"명중 시 입히는 피해량 -(스택)";

    }
}