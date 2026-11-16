using System.Linq;
using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.PresentActions;
using _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects;
using _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects;
using _00_WorkFolder.PAP._02_Scripts.Unit;
using MoreMountains.Feedbacks;
using UnityEngine;
using Scriptables.Styles;
using Scriptables.Animations.Appearances.Built_in;

namespace _00_WorkFolder.PAP._02_Scripts.StatusEffects.EffectData
{
    [CreateAssetMenu(fileName = "Burn", menuName = "StatusEffects/Burn", order = 0)]
    public class Burn : AbstractStatusSO
    {
        [SerializeField] private MMF_Player burnEffect;
        public override void OnTurnEnd(StatusContext ctx)
        {
            UnitView view = SequenceManager.Instance.UnitViews[ctx.Owner];
            
            EffectContext effectCtx = new EffectContext();
            ctx.Instance.owner.TakeDamage(ctx.Instance.Stacks,effectCtx);
            
            foreach (StatusInstance instance in ctx.Instance.owner.StatusInstances.ToList())
            {
                StatusContext statusCtx = new()
                {
                    Owner = ctx.Instance.owner,
                    Damage = ctx.Instance.Stacks,
                    Instance = instance
                };
                instance.Data.OnTakeDamage(statusCtx);
            }
            
            DamageNumberAction damageAction = new DamageNumberAction(view.transform.position, ctx.Instance.Stacks, view.transform, Color.red);
            SequenceManager.Instance.Append(damageAction);

            FeedbackAction feedbackAction = new FeedbackAction(burnEffect, SequenceManager.Instance.UnitViews[ctx.Instance.owner].transform, Quaternion.identity);
            SequenceManager.Instance.Append(feedbackAction);
            
            ctx.Instance.owner.AddStatusInstance(this, -(int)(ctx.Instance.Stacks * 0.5f));

            DrawHealthAction drawHealthAction = new DrawHealthAction(view, ctx.Owner.Health);
            SequenceManager.Instance.Append(drawHealthAction);
        }

        public override string GetDescription(StatusInstance inst) => $"턴 종료 시 체력 {inst.Stacks}피해, {(int)(inst.Stacks * 0.5f)}스택 소모";
        public override string DefaultDescription() => $"턴 종료 시 체력 -(스택)피해, (스택) 절반 소모";

    }
}