using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.PresentActions;
using _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects;
using _00_WorkFolder.PAP._02_Scripts.StatusEffects;
using _00_WorkFolder.PAP._02_Scripts.Unit;
using UnityEngine;

namespace _00_WorkFolder.KJS._00.Scripts.EffectData
{
    [CreateAssetMenu(fileName = "Bleeding", menuName = "StatusEffects/Bleeding", order = 0)]
    
    public class Bleeding : AbstractStatusSO
    {
        public override string GetDescription(StatusInstance inst) => $"스킬 사용시 {inst.Stacks}만큼 피해받고 절반 소모";
        
        public override string DefaultDescription() => $"스킬 사용시 [스택]만큼 피해받고 절반 소모";

        public override void OnSkillUsed(StatusContext ctx)
        {
            UnitView view = SequenceManager.Instance.UnitViews[ctx.Owner];
            ctx.Instance.owner.TakeDamage(ctx.Instance.Stacks, new EffectContext());
            
            DamageNumberAction damageAction = new DamageNumberAction(view.transform.position, ctx.Instance.Stacks, view.transform, Color.red);
            SequenceManager.Instance.Append(damageAction);

            int addValue = ctx.Instance.Stacks / 2;
            ctx.Owner.AddStatusInstance(this, -addValue);
            
            DrawHealthAction drawHealthAction = new DrawHealthAction(view, ctx.Owner.Health);
            SequenceManager.Instance.Append(drawHealthAction);
            
            if (ctx.Instance.Stacks < 1)
            {
                ctx.Owner.RemoveStatusInstance(ctx.Instance);
            }
        }
    }
}
