namespace _00_WorkFolder.PAP._02_Scripts.Passive
{
    public struct PassiveContext
    {
        public Unit.Unit Other;
        public int Damage;

        public PassiveContext(Unit.Unit other, int damage)
        {
            Other = other;
            Damage = damage;
        }
    }
}