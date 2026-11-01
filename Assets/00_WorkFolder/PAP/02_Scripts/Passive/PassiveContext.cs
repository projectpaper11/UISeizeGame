namespace _00_WorkFolder.PAP._02_Scripts.Passive
{
    public struct PassiveContext
    {
        public Unit.Unit Other;
        public int Damage;
        public StatusEffects.AbstractStatusSO AppliedStatus;
        public bool IsReflection;

        public PassiveContext(Unit.Unit other, int damage)
        {
            AppliedStatus = null;
            IsReflection = false;
            Other = other;
            Damage = damage;
        }
    }
}
