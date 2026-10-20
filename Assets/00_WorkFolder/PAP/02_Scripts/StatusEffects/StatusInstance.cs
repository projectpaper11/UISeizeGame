using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.SeizeSystem;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.StatusEffects
{
    public class StatusInstance : ISeizable
    {
        public AbstractStatusSO Data;
        public Unit.Unit owner;

        private int _stacks;

        public StatusInstance(AbstractStatusSO data, Unit.Unit owner)
        {
            Data = data;
            this.owner = owner;
            
        }

        public int Stacks
        {
            get => _stacks;
            set => _stacks = Mathf.Min(value, Data.MaxStack);
        }

        public void Attach(Unit.Unit unit)
        {
            unit.AddStatusInstance(Data, _stacks);
        }

        public void Detach(Unit.Unit unit)
        {
            unit.RemoveStatusInstance(this);
        }
    }
}