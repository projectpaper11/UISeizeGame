using System;
using _00_WorkFolder.KJS._00.Scripts.EffectData;
using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.PresentActions;
using _00_WorkFolder.PAP._02_Scripts.StatusEffects;

namespace _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects
{
    [Serializable]
    public class StanceChangeByStatusEffect : AbstractSkillEffect
    {
        public AbstractStatusSO statusEffect;
        public StanceEnum targetStance;
        public override bool Apply(EffectContext effectContext)
        {
            var statusInstance = effectContext.target.StatusInstances.Find(x => x.Data == statusEffect);
            switch (targetStance)
            {
                case StanceEnum.HEALTH:
                    if (statusInstance != null)
                        effectContext.target.TakeHeal(statusInstance.Stacks, effectContext);
                    break;
                case StanceEnum.MAX_HEALTH:
                    if (statusInstance != null)
                        effectContext.target.MaxHealth += statusInstance.Stacks;
                    break;
                case StanceEnum.DAMAGE:
                    if (statusInstance != null)
                        effectContext.target.Damage+= statusInstance.Stacks;
                    break;
                case StanceEnum.MAX_COST:
                    if (statusInstance != null)
                        effectContext.target.MaxCost += statusInstance.Stacks;
                    break;
                case StanceEnum.COST:
                    if (statusInstance != null)
                        effectContext.target.Cost += statusInstance.Stacks;
                    break;
            }
            return true;
        }
    }
}