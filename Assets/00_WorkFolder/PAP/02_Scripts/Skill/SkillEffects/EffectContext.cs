namespace _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects
{
    public struct EffectContext
    {
        public Unit.Unit caster;
        public Unit.Unit target;
        public Passive.PassiveContext PassiveEvent;
        
        public EffectContext(Unit.Unit c, Unit.Unit t)
        {
            PassiveEvent = default;
            caster = c;
            target = t;
        }
    }
}
