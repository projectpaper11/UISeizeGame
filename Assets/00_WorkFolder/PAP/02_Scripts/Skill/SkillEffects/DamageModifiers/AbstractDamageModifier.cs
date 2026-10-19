using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.DamageModifiers
{
    public abstract class AbstractDamageModifier : MonoBehaviour
    {
        public abstract void Apply(int val, out int damage);
    }
}