using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.StatusEffects
{
    public class StatusInstance
    {
        public AbstractStatusSO Data;

        private int _stacks;

        public StatusInstance(AbstractStatusSO data)
        {
            Data = data;
        }

        public int Stacks
        {
            get => _stacks;
            set => _stacks = Mathf.Min(value, Data.MaxStack);
        }
    }
}