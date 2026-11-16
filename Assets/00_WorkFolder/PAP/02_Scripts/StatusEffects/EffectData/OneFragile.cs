using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using UnityEngine;
using Scriptables.Styles;
using Scriptables.Animations.Appearances.Built_in;

namespace _00_WorkFolder.PAP._02_Scripts.StatusEffects.EffectData
{
    [CreateAssetMenu(fileName = "OneFragile", menuName = "StatusEffects/OneFragile", order = 0)]
    public class OneFragile : AbstractStatusSO
    {
        public override void ModifierTakeDamage(StatusContext ctx, int currentDamage, out int damage)
        {
            damage = currentDamage + ctx.Instance.Stacks;
        }

        public override string GetDescription(StatusInstance inst) => $"피격시 받는 피해량 +{inst.Stacks}\n\n턴 종료 시 소멸";
        public override string DefaultDescription() => $"피격시 받는 피해량 +(스택)\n\n턴 종료 시 소멸";

        public override void OnTurnEnd(StatusContext ctx)
        {
            ctx.Owner.RemoveStatusInstance(ctx.Instance);
        }
    }
}