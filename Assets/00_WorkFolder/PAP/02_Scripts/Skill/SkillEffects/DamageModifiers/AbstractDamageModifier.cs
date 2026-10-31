using System;

namespace _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.DamageModifiers
{
    // SkillDataSO(ScriptableObject) 안에 값으로 들어가야 해서 MonoBehaviour가 아니라 일반 직렬화 클래스다.
    // HitData에서 [SerializeReference]로 들고 있고, 인스펙터에서 종류를 골라 추가한다 (HitDataDrawer)
    [Serializable]
    public abstract class AbstractDamageModifier
    {
        public abstract void Apply(EffectContext ctx, int currentDamage, out int damage);
    }
}
