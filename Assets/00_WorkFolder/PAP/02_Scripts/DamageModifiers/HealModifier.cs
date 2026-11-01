using System;
using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.PresentActions;
using _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects;
using _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.DamageModifiers;
using _00_WorkFolder.PAP._02_Scripts.Unit;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.DamageModifiers
{
    [Serializable]
    public class HealModifier : AbstractDamageModifier
    {
        public int percent;
        public override void Apply(EffectContext ctx, int currentDamage, out int damage)
        {
            damage = currentDamage;
            int heal = (int)(currentDamage * (percent/100f));
            ctx.caster.TakeHeal(heal, ctx);

            UnitView view = SequenceManager.Instance.UnitViews[ctx.caster];
            
            DamageNumberAction damageAction = new DamageNumberAction(view.transform.position, heal, view.transform, new Color(0, 1, 0));
            SequenceManager.Instance.Append(damageAction);
            
            DrawHealthAction drawHealthAction = new DrawHealthAction(view, ctx.caster.Health);
            SequenceManager.Instance.Append(drawHealthAction);
        }
    }
}