using _00_WorkFolder.PAP._02_Scripts.StatusEffects;

namespace _00_WorkFolder.PAP._02_Scripts.Passive
{
    public struct PassiveContext
    {
        public Unit.Unit Owner;
        public Unit.Unit Other;
        public int Damage;
        public StatusInstance Status;
        public int AddCountStatus;

        public PassiveContext(Unit.Unit other, int damage, StatusInstance status = null, int addCount = 0, Unit.Unit owner = null)
        {
            Other = other;
            Damage = damage;
            Status = status;
            AddCountStatus = addCount;
            Owner = owner;
        }
    }
}