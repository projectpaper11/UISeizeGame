using _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects;
using _00_WorkFolder.PAP._02_Scripts.StatusEffects;
using UnityEngine;

namespace _00_WorkFolder.KJS._00.Scripts.EffectData
{
    [CreateAssetMenu(fileName = "Bleeding", menuName = "StatusEffects/Bleeding", order = 0)]
    
    public class Bleeding : AbstractStatusSO
    {
        public override string GetDescription(StatusInstance inst) => $"";
        
        public override string DefaultDescription() => $"";

        public override void ModifierTakeDamage(StatusContext ctx, int currentDamage, out int damage)
        {
            damage = currentDamage + ctx.Instance.Stacks;
        }
    }
}
