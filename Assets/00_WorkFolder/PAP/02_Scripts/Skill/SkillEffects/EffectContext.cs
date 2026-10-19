namespace _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects
{
    public struct EffectContext
    {
        public Unit.Unit caster;
        public Unit.Unit target;
        
        public EffectContext(Unit.Unit c, Unit.Unit t)
        {
            caster = c;
            target = t;
        }
    }
}