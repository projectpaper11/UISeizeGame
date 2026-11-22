using System.Linq;
using _00_WorkFolder.PAP._02_Scripts.Passive;
using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.PresentActions;
using _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects;
using _00_WorkFolder.PAP._02_Scripts.StatusEffects;
using _00_WorkFolder.PAP._02_Scripts.Unit;
using UnityEngine;
using Scriptables.Styles;
using Scriptables.Animations.Appearances.Built_in;

namespace _00_WorkFolder.KJS._00.Scripts.EffectData
{
    [CreateAssetMenu(fileName = "Bleeding", menuName = "StatusEffects/Bleeding", order = 0)]
    
    public class Bleeding : AbstractStatusSO
    {
        public override string GetDescription(StatusInstance inst) => $"스킬 사용시 {inst.Stacks}만큼 피해받고 절반 소모";
        
        public override string DefaultDescription() => $"스킬 사용시 [스택]만큼 피해받고 절반 소모";

        public override void OnSkillUsed(StatusContext ctx)
        {
            int damage = ctx.Instance.Stacks;
            UnitView view = SequenceManager.Instance.UnitViews[ctx.Owner];

            SequenceManager.Instance.Append
                (new DamageNumberAction(view.transform.position, damage, view.transform, Color.red));
            
            int previousHealth = ctx.Owner.Health;
            int healthAfterBleed = ctx.Owner.TakeDamage(damage, new EffectContext(ctx.Owner, ctx.Owner), deferHealthLost: true);
            SequenceManager.Instance.Append(new DrawHealthAction(view, healthAfterBleed));
            foreach (StatusInstance instance in ctx.Instance.owner.StatusInstances.ToList())
            {
                StatusContext statusCtx = new()
                {
                    Owner = ctx.Instance.owner,
                    Damage = damage,
                    Instance = instance
                };
                instance.Data.OnTakeDamage(statusCtx);
            }

            int remaining = damage / 2;
            if (remaining == 0)
                ctx.Owner.RemoveStatusInstance(ctx.Instance);
            else
                ctx.Owner.AddStatusInstance(this, remaining - ctx.Instance.Stacks);

            ctx.Owner.TriggerPassives(PassiveTrigger.OnBleedingTriggered,
                new PassiveContext(null, damage, ctx.Instance, owner: ctx.Owner));

            SequenceManager.Instance.Append(new RefreshStatusAction(view.StatusFrameView, ctx.Owner.StatusInstances));
            ctx.Owner.TriggerHealthLost(previousHealth, ctx.Owner);
        }
    }
}
