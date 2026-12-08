using System.Collections.Generic;
using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.SeizeSystem;
using _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects;
using _00_WorkFolder.PAP._02_Scripts.SO;
using _00_WorkFolder.PAP._02_Scripts.StatusEffects.SO;

namespace _00_WorkFolder.PAP._02_Scripts.Skill
{
    public class SkillInstance : ISeizable
    {
        public SkillDataSO data;
        public Unit.Unit _unit;
        public int usedThisTurn;
        public int cooldownLeft;
        public int battleUseCount;
        private bool _freeNextUse;
        
        public SkillInstance(SkillDataSO data, Unit.Unit unit)
        {
            this.data = data;
            _unit = unit;
        }
        
        public int CurrentCost => _freeNextUse ? 0 : data.Cost + usedThisTurn;

        internal void MakeNextUseFree() => _freeNextUse = true;

        internal int ConsumeCurrentCost()
        {
            int cost = CurrentCost;
            _freeNextUse = false;
            return cost;
        }
        
        public bool OnCooldown() => cooldownLeft > 0;

        public bool CanUse() => (data.battleUseLimit <= 0 || battleUseCount < data.battleUseLimit)
            && CanUseEffects(data.beforeSoloEffects)
            && CanUseEffects(data.skillEffects) && CanUseEffects(data.afterSoloEffects);

        private bool CanUseEffects(List<AbstractSkillEffect> effects)
        {
            return effects == null || effects.TrueForAll(effect => effect == null || effect.CanUse(_unit));
        }
        
        public void Attach(Unit.Unit unit)
        {
            unit.SkillInstances.Add(this);
            unit.Data.skillDatas.Add(data);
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