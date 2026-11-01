using System.Collections.Generic;
using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.Skill;
using _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.Commands
{
    public class SkillCommand : ICommand
    {
        private readonly Unit.Unit _caster;
        private readonly List<Unit.Unit> _targets;
        private readonly SkillInstance _skill;
        
        public delegate UniTaskVoid SkillUsedHandler(SkillInstance skill, Unit.Unit caster, List<Unit.Unit> targets, List<HitInfo> infos);
        
        public SkillCommand(Unit.Unit caster, List<Unit.Unit> targets, SkillInstance skill)
        {
            _caster = caster;
            _targets = targets;
            _skill = skill;
        }
        
        public bool CanExecute()
        {
            return true;
        }

        public void Execute()
        {
            int needCost = _skill.CurrentCost;
            int publicCost = Mathf.Max(0,needCost - _caster.Cost);
            _caster.Cost -= (needCost - publicCost);
            PublicCostManager.Instance.ChangeTeamCost(_caster.CurrentTeam, -publicCost);

            if (_skill.data.skillCooldown <= 0)
                _skill.usedThisTurn++;
            else
                _skill.cooldownLeft = _skill.data.skillCooldown;
            SequenceManager.Instance.UnitViews[_caster].DrawChargeCost();
            EffectContext effectContext = new EffectContext(_caster, null);
            foreach (Unit.Unit target in _targets)
            {
                foreach (AbstractSkillEffect effect in _skill.data.skillEffects)
                {
                    effectContext.target = target; 
                    effect.Apply(effectContext);
                }
            }

            SequenceManager.Instance.Play().Forget();
        }
    }
}