using System.Linq;
using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.PresentActions;
using _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects;
using _00_WorkFolder.PAP._02_Scripts.Unit;
using MoreMountains.Feedbacks;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.StatusEffects.EffectData
{
    [CreateAssetMenu(fileName = "Rock", menuName = "StatusEffects/Rock", order = 0)]
    public class Rock : AbstractStatusSO
    {
        private const int ExplodeDamage = 40;

        [SerializeField] private MMF_Player hitFeedback;

        public override string GetDescription(StatusInstance inst) => $"스택이 5가 되면 모두 잃고 모든 상대에게 {ExplodeDamage}피해";
        public override string DefaultDescription() => $"스택이 5가 되면 모두 잃고 모든 상대에게 {ExplodeDamage}피해";

        public override void OnStackChanged(StatusContext ctx)
        {
            if (ctx.Instance.Stacks == 5)
            {
                foreach (Unit.Unit unit in TurnManager.Instance.GetUnits(ctx.Owner.CurrentTeam,false))
                {
                    UnitView view = SequenceManager.Instance.UnitViews[unit];

                    EffectContext effectCtx = new EffectContext();
                    unit.TakeDamage(ExplodeDamage,effectCtx);
                    
                    foreach (StatusInstance instance in unit.StatusInstances.ToList())
                    {
                        StatusContext statusCtx = new()
                        {
                            Owner = unit,
                            Damage = ExplodeDamage,
                            Instance = instance
                        };
                        instance.Data.OnTakeDamage(statusCtx);
                    }
                    
                    DamageNumberAction damageAction = new DamageNumberAction(view.transform.position, ExplodeDamage, view.transform);
                    SequenceManager.Instance.Append(damageAction);
            
                    DrawHealthAction drawHealthAction = new DrawHealthAction(view, unit.Health);
                    SequenceManager.Instance.Append(drawHealthAction);
                    
                    Vector2 dir = (Vector2)view.transform.position - (Vector2)SequenceManager.Instance.UnitViews[ctx.Owner].transform.position;
                    dir.Normalize();
                    
                    FeedbackAction feedbackAction = new FeedbackAction(hitFeedback, view.transform.position, Quaternion.Euler(new Vector3(0f, 0f, Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 90)));
                    SequenceManager.Instance.Append(feedbackAction);
                }
                
                ctx.Owner.RemoveStatusInstance(ctx.Instance);
            }
        }
    }
}