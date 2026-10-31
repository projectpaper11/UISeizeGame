using _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects;
using _00_WorkFolder.PAP._02_Scripts.StatusEffects;
using UnityEngine;

namespace _00_WorkFolder.KJS._00.Scripts.EffectData
{
    [CreateAssetMenu(fileName = "Indefinite", menuName = "StatusEffects/Indefinite", order = 0)]
    
    public class IndefiniteStatus : AbstractStatusSO
    {
        public override string GetDescription(StatusInstance inst) => $"피해를 0으로 만들고 피해를 축적 턴 종료 시 {inst.Stacks}만큼 피해를 받고 소멸 ";
        
        public override string DefaultDescription() => $"피해를 0으로 만들고 피해를 (스택)에 축적 턴 종료 시 스택만큼 피해를 받고 소멸";
        

        public override void AfterModifierTakeDamage(StatusContext ctx, int currentDamage, out int damage)
        {
            ctx.Instance.Stacks += currentDamage;
            damage = 0;
        }

        public override void OnTurnEnd(StatusContext ctx)
        {
            ctx.Owner.TakeDamage(ctx.Instance.Stacks, new EffectContext());
            ctx.Owner.RemoveStatusInstance(ctx.Instance);
        }
    }
}