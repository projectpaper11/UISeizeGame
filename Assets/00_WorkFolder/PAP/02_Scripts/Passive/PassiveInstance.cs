using _00_WorkFolder.PAP._02_Scripts.SeizeSystem;
using _00_WorkFolder.PAP._02_Scripts.SO;

namespace _00_WorkFolder.PAP._02_Scripts.Passive
{
    public class PassiveInstance : ISeizable
    {
        public PassiveDataSO data;
        public Unit.Unit _unit;
        public bool enableValue = true;
        public int useCount;
        internal int LastActivatedRound { get; set; } = -1;

        public PassiveInstance(Unit.Unit unit,PassiveDataSO data)
        {
            this.data = data;
            _unit = unit;
        }

        public void Attach(Unit.Unit unit)
        {
            enableValue = true;
            unit.PassiveInstances.Add(this);
            unit.Data.passiveDatas.Add(data);
            _unit = unit;
        }

        public void Detach(Unit.Unit unit)
        {
            unit.PassiveInstances.Remove(this);
        }
    }
}