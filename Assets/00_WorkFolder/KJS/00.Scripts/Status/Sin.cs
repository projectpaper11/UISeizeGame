using _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects;
using _00_WorkFolder.PAP._02_Scripts.StatusEffects;
using UnityEngine;
using Scriptables.Styles;
using Scriptables.Animations.Appearances.Built_in;

namespace _00_WorkFolder.KJS._00.Scripts.EffectData
{
    [CreateAssetMenu(fileName = "Sin", menuName = "StatusEffects/Sin", order = 0)]
    
    public class Sin : AbstractStatusSO
    {
        public override string GetDescription(StatusInstance inst) => $"받는 피해 + {inst.Stacks}";
        
        public override string DefaultDescription() => $"받는 피해 + [스택]";

        public override void ModifierTakeDamage(StatusContext ctx, int currentDamage, out int damage)
        {
            damage = currentDamage + ctx.Instance.Stacks;
        }
    }
}
