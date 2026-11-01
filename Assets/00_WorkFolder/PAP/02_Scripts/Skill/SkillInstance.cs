using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.SeizeSystem;
using _00_WorkFolder.PAP._02_Scripts.SO;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.Skill
{
    public class SkillInstance : ISeizable
    {
        public SkillDataSO data;
        public Unit.Unit _unit;
        public int usedThisTurn;
        public int cooldownLeft;

        public SkillInstance(SkillDataSO data, Unit.Unit unit)
        {
            this.data = data;
            _unit = unit;
        }
        
        public int CurrentCost => data.SkillType == SkillType.Attack ? Mathf.Max(1,data.Cost) * (usedThisTurn+1) : data.Cost;
        
        public bool OnCooldown() => cooldownLeft > 0;
        
        public void Attach(Unit.Unit unit)
        {
            unit.SkillInstances.Add(this);
            SequenceManager.Instance.UnitViews[unit].UnitUI.AddSkill(this,
                SequenceManager.Instance.UnitViews[_unit].UnitUI.SkillViews[this]);
            _unit = unit;
        }

        public void Detach(Unit.Unit unit)
        {
            unit.SkillInstances.Remove(this);
            SequenceManager.Instance.UnitViews[unit].UnitUI.RemoveSkill(this);
        }
        
        
    }
}