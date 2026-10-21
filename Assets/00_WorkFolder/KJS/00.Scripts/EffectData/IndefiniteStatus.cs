using _00_WorkFolder.PAP._02_Scripts.StatusEffects;
using UnityEngine;

namespace _00_WorkFolder.KJS._00.Scripts.EffectData
{
    [CreateAssetMenu(fileName = "Indefinite", menuName = "StatusEffects/Indefinite", order = 0)]
    
    public class IndefiniteStatus : AbstractStatusSO
    {
        public override string GetDescription(StatusInstance inst) => $"피해를 0으로 만들고 피해를 축적 -{inst.Stacks}\n\n턴 종료 시 수치만큼 피해를 받고 소멸 \n";
        
        public override string DefaultDescription() => $"피해를 0으로 만들고 피해를 스택에 축적\n\n턴 종료 시 스택만큼 피해를 받고 소멸 \n";
        


        public override void ModifierTakeDamage(StatusContext ctx, out int damage)
        {
            damage = ctx.Damage + ctx.Instance.Stacks;
        }

        public override void OnTurnEnd(StatusContext ctx)
        {
            
        }
    }
}