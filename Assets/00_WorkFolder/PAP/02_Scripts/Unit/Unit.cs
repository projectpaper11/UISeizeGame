using System;
using System.Collections.Generic;
using System.Linq;
using _00_WorkFolder.KJS._00.Scripts.Dictionary;
using _00_WorkFolder.KJS._00.Scripts.EffectData;
using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.Passive;
using _00_WorkFolder.PAP._02_Scripts.SeizeSystem;
using _00_WorkFolder.PAP._02_Scripts.Skill;
using _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects;
using _00_WorkFolder.PAP._02_Scripts.SO;
using _00_WorkFolder.PAP._02_Scripts.StatusEffects;
using NUnit.Framework;
using UnityEngine;
using TargetType = _00_WorkFolder.PAP._02_Scripts.Passive.TargetType;

namespace _00_WorkFolder.PAP._02_Scripts.Unit
{
    public class Unit
    {
        public UnitDataSO Data { get; private set; }

        public int Health { get; private set; }
        public int MaxHealth;
        public int Damage;
        public const int MaxCostLimit = 10;
        private int _maxCost;
        private int _cost;
        public int MaxCost
        {
            get => _maxCost;
            set => _maxCost = Mathf.Min(value, MaxCostLimit);
        }
        public int Cost
        {
            get => _cost;
            set => _cost = Mathf.Min(value, MaxCostLimit);
        }
        public bool IsDead { get; private set; }

        public bool IsStunt { get; private set; } = false;

        public Team CurrentTeam { get; private set; }
        public List<SkillInstance> SkillInstances { get; private set; }
        public List<PassiveInstance> PassiveInstances { get; private set; }
        public List<StatusInstance> StatusInstances { get; private set; }
        public event Action OnStatusChanged;

        public Unit(UnitDataSO data, Team team)
        {
            Data = data;
            CurrentTeam = team;
            Health = data.health;
            MaxHealth = Health;
            Damage = data.damage;
            Cost = 0;
            MaxCost = data.cost;

            if (data.isMain)
                SeizeMainManager.Instance.mainUnit = this;
            
            SkillInstances = new List<SkillInstance>();
            foreach (SkillDataSO skill in data.skillDatas)
            {
                SkillInstance instance = new(skill, this);
                if(DictionaryManager.Instance != null && DictionaryManager.Instance.passiveDictionaryData.TryDiscover(skill.skillName));
                {
                    DictionaryManager.Instance.Save(DictionaryManager.Instance.passiveDictionaryData);
                }
                SkillInstances.Add(instance);
            }
            
            PassiveInstances = new List<PassiveInstance>();
            foreach (PassiveDataSO passive in data.passiveDatas)
            {
                PassiveInstance instance = new(this, passive);
                if(DictionaryManager.Instance != null && DictionaryManager.Instance.passiveDictionaryData.TryDiscover(passive.PassiveName));
                {
                    DictionaryManager.Instance.Save(DictionaryManager.Instance.passiveDictionaryData);
                }
                PassiveInstances.Add(instance);
            }
            
            StatusInstances = new List<StatusInstance>();
        }

        public bool TryGetSkill(out SkillInstance instance)
        {
            if (IsDead)
            {
                instance = null;
                return false;
            }
            if (IsStunt)
            {
                instance = null;
                return false;
            }

            foreach (SkillInstance inst in SkillInstances.OrderByDescending(x => x.data.skillCooldown).ThenBy(x => x.usedThisTurn).ThenByDescending(x => x.CurrentCost))
            {
                if (Cost + PublicCostManager.Instance.GetTeamCost(CurrentTeam)>= inst.CurrentCost && !inst.OnCooldown())
                {
                    instance = inst;
                    return true;
                }
            }
            instance = null;
            return false;
        }

        public void TriggerPassives(PassiveTrigger trigger, PassiveContext passiveContext)
        {
            foreach (PassiveInstance inst in PassiveInstances)
                foreach (PassiveDataTrigger trig in inst.data.dataTrigger)
                if (trig.Trigger == trigger)
                    foreach (AbstractSkillEffect effect in trig.Effects)
                    {
                        List<Unit> targets = new List<Unit>();
                        switch (trig.targetType)
                        {
                            case TargetType.Self:
                                targets.Add(this);
                                break;
                            case TargetType.AllAllies:
                                foreach (Unit unit in TurnManager.Instance.GetUnits(CurrentTeam,true))
                                    targets.Add(unit);
                                break;
                            case TargetType.AllEnemies:
                                foreach (Unit unit in TurnManager.Instance.GetUnits(CurrentTeam,false))
                                    targets.Add(unit);
                                break;
                            case TargetType.Opponent:
                                if (passiveContext.Other != null) targets.Add(passiveContext.Other);
                                break;
                            case TargetType.Everyone:
                                targets = TurnManager.Instance.GetUnits().ToList();
                                break;
                        }

                        bool stop = false;
                        foreach (Unit target in targets)
                        {
                            EffectContext effectContext = new EffectContext(this,
                                target,
                                passiveContext.Status,
                                passiveContext.AddCountStatus)
                            {
                                isReflection = passiveContext.IsReflection ,
                                passiveInstance = inst
                            };
                            if (!effect.Apply(effectContext))
                            {
                                stop = true;
                                break;
                            }
                        }

                        if (stop)
                            break;
                    }
        }

        public StatusInstance AddStatusInstance(AbstractStatusSO status, int count, Unit sender = null, bool isReflection = false)
        {
            StatusInstance instance = StatusInstances.Find(x => x.Data == status);
            if (instance != null)
            {
                instance.Stacks += count;
            }
            else
            {
                instance = new StatusInstance(status,this)
                {
                    Stacks = count
                };
                StatusInstances.Add(instance);
                if (instance.Stacks > 0)
                {
                    var received = new PassiveContext(sender, 0, instance, instance.Stacks) { IsReflection = isReflection };
                    TriggerPassives(PassiveTrigger.OnChangeStatus, received);
                }
            }

            StatusContext ctx = new StatusContext()
            {
                Instance = instance,
                Owner = this,
            };
            instance.Data.OnStackChanged(ctx);
            
            _ = SequenceManager.Instance.Play();
            OnStatusChanged?.Invoke();
            return instance;
        }

        public void RemoveStatusInstance(StatusInstance instance)
        {
            StatusInstances.Remove(StatusInstances.Find(x => x.Data == instance.Data));

            if (!instance.Data.Temp)
            {
                PassiveContext ctx = new PassiveContext();
                TriggerPassives(PassiveTrigger.OnRemoveStack,ctx);
            }
            
            StatusContext ctx2 = new StatusContext()
            {
                Instance = instance,
                Owner = this,
            };
            
            instance.Data.OnBuffRemoved(ctx2);
            
            OnStatusChanged?.Invoke();
        }
        
        public void SetDead() => IsDead = true;
        
        public void EnableStunt() => IsStunt = true;
        
        public void DisEnableStunt() => IsStunt = false;
        


        public int TakeDamage(int damage, EffectContext context)
        {
            if (Health <= 0) return 0;
            Health = Mathf.Max(0, Health - damage);
            return Health;
        }

        public int TakeHeal(int heal, EffectContext context)
        {
            Health = Mathf.Min(MaxHealth, Health + heal);
            return Health;
        }
    }
}
