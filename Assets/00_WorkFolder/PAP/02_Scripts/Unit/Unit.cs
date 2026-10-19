using System;
using System.Collections.Generic;
using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.Passive;
using _00_WorkFolder.PAP._02_Scripts.SeizeSystem;
using _00_WorkFolder.PAP._02_Scripts.Skill;
using _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects;
using _00_WorkFolder.PAP._02_Scripts.SO;
using _00_WorkFolder.PAP._02_Scripts.StatusEffects;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.Unit
{
    public class Unit
    {
        public UnitDataSO Data { get; private set; }
        
        private int _health;
        public int MaxHealth;
        public int Damage;
        public int MaxCost;
        public int Cost;
        public Team CurrentTeam { get; private set; }
        public List<SkillInstance> SkillInstances { get; private set; }
        public List<PassiveInstance> PassiveInstances { get; private set; }
        public List<StatusInstance> StatusInstances { get; private set; }
        public event Action OnStatusChanged;

        public Unit(UnitDataSO data, Team team)
        {
            Data = data;
            CurrentTeam = team;
            _health = data.health;
            MaxHealth = _health;
            Damage = data.damage;
            Cost = data.cost;
            MaxCost = data.cost;

            if (data.isMain)
                SeizeMainManager.Instance.mainUnit = this;
            
            SkillInstances = new List<SkillInstance>();
            foreach (SkillDataSO skill in data.skillDatas)
            {
                SkillInstance instance = new(skill, this);
                SkillInstances.Add(instance);
            }
            
            PassiveInstances = new List<PassiveInstance>();
            foreach (PassiveDataSO passive in data.passiveDatas)
            {
                PassiveInstance instance = new(this, passive);
                PassiveInstances.Add(instance);
            }
            
            StatusInstances = new List<StatusInstance>();
        }
        
        public void TriggerPassives(PassiveTrigger trigger, PassiveContext passiveContext)
        {
            foreach (PassiveInstance inst in PassiveInstances)
                if (inst.data.Trigger == trigger)
                    foreach (AbstractSkillEffect effect in inst.data.Effects)
                    {
                        List<Unit> targets = new List<Unit>();
                        switch (inst.data.Target)
                        {
                            case PassiveTarget.Self:
                                targets.Add(this);
                                break;
                            case PassiveTarget.AllAllies:
                                foreach (Unit unit in TurnManager.Instance.GetUnits(CurrentTeam,true))
                                    targets.Add(unit);
                                break;
                            case PassiveTarget.AllEnemies:
                                foreach (Unit unit in TurnManager.Instance.GetUnits(CurrentTeam,false))
                                    targets.Add(unit);
                                break;
                            case PassiveTarget.Opponent:
                                targets.Add(passiveContext.Other);
                                break;
                        }

                        foreach (Unit target in targets)
                        {
                            EffectContext effectContext = new EffectContext(this,target);
                            effect.Apply(effectContext);
                        }
                    }
        }

        public void AddStatusInstance(AbstractStatusSO status, int count)
        {
            StatusInstance instance = StatusInstances.Find(x => x.Data == status);
            if (instance != null)
                instance.Stacks += count;
            else
            {
                instance = new StatusInstance(status)
                {
                    Stacks = count
                };
                StatusInstances.Add(instance);
            }
            OnStatusChanged?.Invoke();
        }

        public void RemoveStatusInstance(StatusInstance instance)
        {
            StatusInstances.Remove(instance);
            OnStatusChanged?.Invoke();
        }


        public int TakeDamage(int damage, EffectContext context)
        {
            _health = Mathf.Max(0, _health - damage);
            return _health;
        }
    }
}