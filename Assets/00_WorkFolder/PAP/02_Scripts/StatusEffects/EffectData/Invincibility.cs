using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.PresentActions;
using _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects;
using UnityEngine;
using Scriptables.Styles;
using Scriptables.Animations.Appearances.Built_in;

namespace _00_WorkFolder.PAP._02_Scripts.StatusEffects.EffectData
{
    [CreateAssetMenu(fileName = "Invincibility", menuName = "StatusEffects/Invincibility", order = 0)]
    public class Invincibility : AbstractStatusSO
    {
        public override void OnTakeDamage(StatusContext ctx)
        {
            if (ctx.Owner.Health <= 0)
            {
                int health = ctx.Owner.TakeHeal(1,new EffectContext());
                ctx.Owner.AddStatusInstance(ctx.Instance.Data, -1);
                if (ctx.Instance.Stacks <= 0)
                    ctx.Owner.RemoveStatusInstance(ctx.Instance);
                DrawHealthAction drawAction = new DrawHealthAction(SequenceManager.Instance.UnitViews[ctx.Owner], health);
                SequenceManager.Instance.Append(drawAction);
            }
        }

        public override string GetDescription(StatusInstance inst) => $"체력이 0이 되지 않음, 스택 1 잃음";
        public override string DefaultDescription() => $"체력이 0이 되지 않음, 스택 1 잃음";

    }
}