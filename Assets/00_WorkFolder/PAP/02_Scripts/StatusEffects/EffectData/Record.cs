using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.PresentActions;
using _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects;
using _00_WorkFolder.PAP._02_Scripts.Unit;
using UnityEngine;
using Scriptables.Styles;
using Scriptables.Animations.Appearances.Built_in;

namespace _00_WorkFolder.PAP._02_Scripts.StatusEffects.EffectData
{
    [CreateAssetMenu(fileName = "Record", menuName = "StatusEffects/Record", order = 0)]
    public class Record : AbstractStatusSO
    {
        public override void OnHit(StatusContext ctx)
        {
            ctx.Instance.Stacks += ctx.Damage/2;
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

        public override string GetDescription(StatusInstance inst) => $"(받은 피해/2) 만큼 스택을 얻음\n\n턴 시작 시 체력 +{inst.Stacks}, 스택을 모두 잃음";
        public override string DefaultDescription() => $"받은 피해 만큼 스택을 얻음\n\n턴 시작 시 체력 +(스택), 스택을 모두 잃음";

    }
}