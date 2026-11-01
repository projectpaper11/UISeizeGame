using _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects;
using _00_WorkFolder.PAP._02_Scripts.StatusEffects;

namespace _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects
{
    public struct EffectContext
    {
        public Unit.Unit caster;
        public Unit.Unit target;
        public StatusInstance statusEffect;
        public int addCountStatus;
        public bool isReflection;
        
        public EffectContext(Unit.Unit c, Unit.Unit t, StatusInstance s = null, int addCounts = 0)
        {
            caster = c;
            target = t;
            statusEffect = s;
            addCountStatus = addCounts;
            isReflection = false;
        }
    }
}
