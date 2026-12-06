using System;
using System.Linq;
using _00_WorkFolder.PAP._02_Scripts.Effect;
using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.PresentActions;
using _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects;
using _00_WorkFolder.PAP._02_Scripts.StatusEffects;
using _00_WorkFolder.PAP._02_Scripts.Unit;
using MoreMountains.Feedbacks;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.Passive.PassiveOnlyEffect
{
    [Serializable]
    public class DamageOther : AbstractSkillEffect
    {
        public int damage;
        public int lostHealthPercent;
        public MMF_Player vfx;

        public override bool Apply(EffectContext effectContext)
        {
            Unit.Unit caster = effectContext.caster;
            int amount = damage + (caster.MaxHealth - caster.Health) * lostHealthPercent / 100;
            if (amount <= 0) return true;

            var sequence = SequenceManager.Instance;
            sequence.UnitViews.TryGetValue(caster, out var casterView);
            foreach (Unit.Unit unit in TurnManager.Instance.GetUnits(caster.CurrentTeam, false))
            {
                int previousHealth = unit.Health;
                int currentHealth = unit.TakeDamage(amount, effectContext);

                UnitView view = sequence.UnitViews[unit];
                if (previousHealth > 0)
                    sequence.Append(new SkillHitAction(view, casterView, vfx, false, SkillImpactStyle.Arcane,
                        Mathf.InverseLerp(0.06f, 0.5f, amount / (float)Mathf.Max(1, unit.MaxHealth)),
                        guarded: currentHealth == previousHealth));
                DamageNumberAction damageAction = new DamageNumberAction(view.transform.position, amount, view.transform, Color.red);
                SequenceManager.Instance.Append(damageAction);



                foreach (StatusInstance instance in unit.StatusInstances.ToList())
                {
                    StatusContext statusCtx = new()
                    {
                        Owner = unit,
                        Damage = amount,
                        Instance = instance,
                    };
                    instance.Data.OnTakeDamage(statusCtx);
                }

                DrawHealthAction drawHealthAction = new DrawHealthAction(view, unit.Health);
                SequenceManager.Instance.Append(drawHealthAction);
                
                
            }
            return true;
        }
    }
}
