using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.SO;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.StatusEffects.EffectData
{
    [CreateAssetMenu(fileName = "OnePatience", menuName = "StatusEffects/OnePatience", order = 0)]
    public class OnePatience : AbstractStatusSO
    {
        [SerializeField]private PassiveDataSO passiveData;
        public override void ModifierTakeDamage(StatusContext ctx, out int damage)
        {
            damage = Mathf.Max(0,ctx.Damage - ctx.Instance.Stacks);
        }
        
        public override string GetDescription(StatusInstance inst) => $"피격 시 받는 피해량 -{inst.Stacks}\n\n턴 종료 시 소멸";
        public override string DefaultDescription() => $"피격 시 받는 피해량 -(스택)\n\n턴 종료 시 소멸";

        public override void OnTurnEnd(StatusContext ctx)
        {
                var data = ctx.Owner.PassiveInstances.Find(x => x.data == passiveData);
                if (data != null)
                {
                    int nextValue = ctx.Instance.Stacks /= 2;
                    if (nextValue < 1)
                    {
                        ctx.Owner.RemoveStatusInstance(ctx.Instance);
                        return;
                    }
                    ctx.Owner.AddStatusInstance(this, ctx.Instance.Stacks - nextValue );
                    
                }
                else
                {
                    ctx.Owner.RemoveStatusInstance(ctx.Instance);
                }
        }
    }
}
