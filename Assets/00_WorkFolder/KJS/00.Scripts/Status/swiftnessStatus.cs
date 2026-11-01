using _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects;
using _00_WorkFolder.PAP._02_Scripts.StatusEffects;
using UnityEngine;

namespace _00_WorkFolder.KJS._00.Scripts.EffectData
{
    [CreateAssetMenu(fileName = "SwiftnessStatus", menuName = "StatusEffects/SwiftnessStatus", order = 0)]
    
    public class SwiftnessStatus : AbstractStatusSO
    {
        public override string GetDescription(StatusInstance inst) => $"받는 피해 + {inst.Stacks}";
        
        public override string DefaultDescription() => $"받는 피해 + [스택]";

        public override void ModifierTakeDamage(StatusContext ctx, int currentDamage, out int damage)
        {
            damage = currentDamage + ctx.Instance.Stacks;
        }
    }
}
