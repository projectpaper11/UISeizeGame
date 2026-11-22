using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using UnityEngine;
using Scriptables.Styles;
using Scriptables.Animations.Appearances.Built_in;

namespace _00_WorkFolder.PAP._02_Scripts.StatusEffects.EffectData
{
    [CreateAssetMenu(fileName = "Patience", menuName = "StatusEffects/Patience", order = 0)]
    public class OnePatience : AbstractStatusSO
    {
        public override void ModifierTakeDamage(StatusContext ctx, int currentDamage, out int damage)
        {
            damage = Mathf.Max(0,currentDamage - ctx.Instance.Stacks);
        }
        
        public override string GetDescription(StatusInstance inst) => $"피격 시 받는 피해량 -{inst.Stacks}\n\n턴 종료 시 소멸";
        public override string DefaultDescription() => $"피격 시 받는 피해량 -(스택)\n\n턴 종료 시 소멸";

        public override void OnTurnEnd(StatusContext ctx)
        {
            ctx.Owner.RemoveStatusInstance(ctx.Instance);
        }
    }
}
