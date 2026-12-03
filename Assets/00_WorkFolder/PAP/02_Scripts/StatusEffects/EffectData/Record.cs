using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.PresentActions;
using _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects;
using _00_WorkFolder.PAP._02_Scripts.Unit;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.StatusEffects.EffectData
{
    [CreateAssetMenu(fileName = "Record", menuName = "StatusEffects/Record", order = 0)]
    public class Record : AbstractStatusSO
    {
        private const int HealDivisor = 3;   // 받은 피해의 1/3만 회복 (1/2은 1레벨 보상치고 너무 셌음)

        public override void OnHit(StatusContext ctx)
        {
            ctx.Instance.Stacks += ctx.Damage / HealDivisor;
        }

        public override void OnTurnEnd(StatusContext ctx)
        {
            UnitView view = SequenceManager.Instance.UnitViews[ctx.Owner];
            
            EffectContext effectCtx = new EffectContext();
            ctx.Instance.owner.TakeHeal(ctx.Instance.Stacks,effectCtx);
            
            DamageNumberAction damageAction = new DamageNumberAction(view.transform.position, ctx.Instance.Stacks, view.transform, new Color(0, 1, 0));
            SequenceManager.Instance.Append(damageAction);
            
            ctx.Instance.owner.AddStatusInstance(this, -ctx.Instance.Stacks);

            DrawHealthAction drawHealthAction = new DrawHealthAction(view, ctx.Owner.Health);
            SequenceManager.Instance.Append(drawHealthAction);
        }

        public override string GetDescription(StatusInstance inst) => $"(받은 피해/{HealDivisor}) 만큼 스택을 얻음\n\n턴 시작 시 체력 +{inst.Stacks}, 스택을 모두 잃음";
        public override string DefaultDescription() => $"(받은 피해/{HealDivisor}) 만큼 스택을 얻음\n\n턴 시작 시 체력 +(스택), 스택을 모두 잃음";

    }
}