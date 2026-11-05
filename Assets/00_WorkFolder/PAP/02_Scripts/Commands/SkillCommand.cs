using System.Collections.Generic;
using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.PresentActions;
using _00_WorkFolder.PAP._02_Scripts.Skill;
using _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects;
using _00_WorkFolder.PAP._02_Scripts.StatusEffects;
using _00_WorkFolder.PAP._02_Scripts.StatusEffects.EffectData;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.Commands
{
    public class SkillCommand : ICommand
    {
        private readonly Unit.Unit _caster;
        private readonly List<Unit.Unit> _targets;
        private readonly SkillInstance _skill;
        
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
            {
                StatusInstance targetInst = _caster.StatusInstances.Find(x => x.Data as Swift);
                if (targetInst != null)
                {
                    _caster.AddStatusInstance(targetInst.Data, -1);
                    
                    if (targetInst.Stacks <= 0)
                        _caster.RemoveStatusInstance(targetInst);
                    
                    RefreshStatusAction action = new RefreshStatusAction(SequenceManager.Instance.UnitViews[_caster].StatusFrameView, _caster.StatusInstances);
                    SequenceManager.Instance.Append(action);
                }
                else
                    _skill.usedThisTurn++;
            }
            else
                _skill.cooldownLeft = _skill.data.skillCooldown;
            SequenceManager.Instance.UnitViews[_caster].DrawChargeCost();
            
            foreach (StatusInstance instance in _caster.StatusInstances.ToArray())
            {
                if (!_caster.StatusInstances.Contains(instance)) continue;

                instance.Data.OnSkillUsed(new StatusContext
                {
                    Owner = _caster,
                    Instance = instance
                });
            }
            
            EffectContext effectContext = new EffectContext(_caster, null);
            foreach (AbstractSkillEffect effect in _skill.data.beforeSoloEffects)
            {
                effectContext.target = _targets[0]; 
                effect.Apply(effectContext);
            }
            foreach (Unit.Unit target in _targets)
            {
                foreach (AbstractSkillEffect effect in _skill.data.skillEffects)
                {
                    effectContext.target = target; 
                    effect.Apply(effectContext);
                }
            }
            foreach (AbstractSkillEffect effect in _skill.data.afterSoloEffects)
            {
                effectContext.target = _targets[0]; 
                effect.Apply(effectContext);
            }

            SequenceManager.Instance.Play().Forget();
        }
    }
}