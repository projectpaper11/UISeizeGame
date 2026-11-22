using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using UnityEngine;
using Scriptables.Styles;
using Scriptables.Animations.Appearances.Built_in;

namespace _00_WorkFolder.PAP._02_Scripts.StatusEffects.EffectData
{
    [CreateAssetMenu(fileName = "Target", menuName = "StatusEffects/Target", order = 0)]
    public class Target : AbstractStatusSO
    {
        public override void ModifierTakeDamage(StatusContext ctx, int currentDamage, out int damage)
        {
            damage = currentDamage + (int)(ctx.Damage * 0.5f);
        }
        
        public override void OnTurnEnd(StatusContext ctx)
        {
            ctx.Owner.RemoveStatusInstance(ctx.Instance);
        }

        public override string GetDescription(StatusInstance inst) => $"입는 피해량 +50%\n\n턴 종료 시 소멸";
        public override string DefaultDescription() => $"입는 피해량 +50%\n\n턴 종료 시 소멸";
    }
}