using _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects;
using _00_WorkFolder.PAP._02_Scripts.StatusEffects;
using UnityEngine;

namespace _00_WorkFolder.KJS._00.Scripts.EffectData
{
    [CreateAssetMenu(fileName = "Indefinite", menuName = "StatusEffects/Indefinite", order = 0)]
    
    public class StuntStatus : AbstractStatusSO
    {
        public override string GetDescription(StatusInstance inst) => $"이번 턴 행동 불가 ";
        
        public override string DefaultDescription() => $"이번 턴 행동 불가 ";
        

        public override void ModifierTakeDamageMultiplier(StatusContext ctx, out int damage)
        {
            ctx.Instance.Stacks += ctx.Damage;
            damage = 0;
        }

        public override void OnTurnEnd(StatusContext ctx)
        {
            ctx.Sender.TakeDamage(ctx.Instance.Stacks, new EffectContext());
            ctx.Owner.RemoveStatusInstance(ctx.Instance);
        }
    }
}