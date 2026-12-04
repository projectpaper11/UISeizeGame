using _00_WorkFolder.PAP._02_Scripts.PresentActions;
using _00_WorkFolder.PAP._02_Scripts.StatusEffects.EffectData;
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
        // 플레이어 팀 최대 마나 상한 (승천 단계에 따라 BattleSetup이 전투 시작 때 정한다)
        public static int PlayerCostLimit { get; set; } = MaxCostLimit;
        private int _maxCost;
        private int _cost;
        private int CostLimit => CurrentTeam == Team.Player ? PlayerCostLimit : MaxCostLimit;
        public int MaxCost
        {
            get => _maxCost;
            set => _maxCost = Mathf.Min(value, CostLimit);
        }
        public int Cost
        {
            get => _cost;
            set => _cost = Mathf.Min(value, CostLimit);
        }
        public bool IsDead { get; private set; }

        private int _frostImmunityTurns;

        public bool IsStunt => StatusInstances.Exists(instance => instance.Data is Stunt);

        public Team CurrentTeam { get; private set; }
        internal Unit Summoner { get; set; }
        internal int SummonedOnTurn { get; set; }
        public List<SkillInstance> SkillInstances { get; private set; }
        public List<PassiveInstance> PassiveInstances { get; private set; }
        public List<StatusInstance> StatusInstances { get; private set; }
        public event Action OnStatusChanged;

        public void ScaleStats(float healthRate, float damageRate)
        {
            MaxHealth = Mathf.Max(1, Mathf.RoundToInt(MaxHealth * healthRate));
            Health = MaxHealth;
            Damage = Mathf.RoundToInt(Damage * damageRate);
        }

        public Unit(UnitDataSO data, Team team, int healthBonus = 0, int damageBonus = 0)
        {
            Data = data;
            CurrentTeam = team;
            Health = data.health + healthBonus;
            MaxHealth = Health;
            Damage = data.damage + damageBonus;
            Cost = 0;
            MaxCost = data.cost;

            if (data.isMain)
                SeizeMainManager.Instance.mainUnit = this;
            
            SkillInstances = new List<SkillInstance>();
            foreach (SkillDataSO skill in data.skillDatas)
            {
                SkillInstance instance = new(skill, this);
                if(DictionaryManager.Instance != null && team == Team.Player && DictionaryManager.Instance.skillDictionaryData.TryDiscover(skill.skillName) )
                {
                    DictionaryManager.Instance.Save(DictionaryManager.Instance.skillDictionaryData);
                }
                SkillInstances.Add(instance);
            }
            
            PassiveInstances = new List<PassiveInstance>();
            foreach (PassiveDataSO passive in data.passiveDatas)
            {
                PassiveInstance instance = new(this, passive);
                if(DictionaryManager.Instance != null && team == Team.Player && DictionaryManager.Instance.passiveDictionaryData.TryDiscover(passive.PassiveName) )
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
                if (Cost + PublicCostManager.Instance.GetTeamCost(CurrentTeam)>= inst.CurrentCost && !inst.OnCooldown() && inst.CanUse())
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
                if (inst.enableValue && trig.Trigger == trigger)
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
                            case TargetType.OtherAllies:
                                foreach (Unit unit in TurnManager.Instance.GetUnits(CurrentTeam,true))
                                    if (unit != this) targets.Add(unit);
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
                                passiveInstance = inst,
                                skillUse = passiveContext.SkillUse,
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
            if (status is Frost && _frostImmunityTurns > 0)
                return null;

            StatusInstance instance = StatusInstances.Find(x => x.Data == status);
            bool isNewStatus = instance == null;
            int previousStacks = instance?.Stacks ?? 0;
            if (isNewStatus)
            {
                instance = new StatusInstance(status, this) { Stacks = count };
                StatusInstances.Add(instance);
            }
            else
            {
                instance.Stacks += count;
            }

            if (previousStacks <= 0 && instance.Stacks > 0 && status.ActivationSound)
                SequenceManager.Instance.Append(new StatusActivationSoundAction(status.ActivationSound));

            if (isNewStatus && instance.Stacks > 0)
            {
                var received = new PassiveContext(sender, 0, instance, instance.Stacks) { IsReflection = isReflection };
                TriggerPassives(PassiveTrigger.OnChangeStatus, received);
            }

            StatusContext ctx = new StatusContext()
            {
                Instance = instance,
                Owner = this,
                Sender = sender,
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
        
        internal bool TryStartFrostImmunity()
        {
            if (_frostImmunityTurns > 0) return false;

            // Count the turn lost to Stunt and two recovery turns for this unit.
            _frostImmunityTurns = 3;
            return true;
        }

        internal void AdvanceFrostImmunity()
        {
            if (_frostImmunityTurns > 0)
                _frostImmunityTurns--;
        }
        


        public int TakeDamage(int damage, EffectContext context, bool bypassShield = false, bool deferHealthLost = false)
        {
            if (Health <= 0) return 0;

            int previousHealth = Health;
            if (!bypassShield && damage > 0)
                damage = AbsorbWithShield(damage);

            Health = Mathf.Max(0, Health - damage);
            if (!deferHealthLost)
                TriggerHealthLost(previousHealth, context.caster);
            return Health;
        }

        internal void TriggerHealthLost(int previousHealth, Unit attacker)
        {
            if (Health > 0 && Health < previousHealth)
                TriggerPassives(PassiveTrigger.OnHealthLost, new PassiveContext(attacker, previousHealth - Health));
        }

        private int AbsorbWithShield(int damage)
        {
            var shield = StatusInstances.Find(status => status.Data is Shield && status.Stacks > 0);
            if (shield == null) return damage;

            int absorbed = Mathf.Min(damage, shield.Stacks);
            shield.Stacks -= absorbed;
            if (shield.Stacks == 0)
                RemoveStatusInstance(shield);

            var sequence = SequenceManager.Instance;
            if (sequence != null && sequence.UnitViews.TryGetValue(this, out var view))
                sequence.Append(new RefreshStatusAction(view.StatusFrameView, StatusInstances));
            return damage - absorbed;
        }

        public int TakeHeal(int heal, EffectContext context)
        {
            Health = Mathf.Min(MaxHealth, Health + heal);
            return Health;
        }
    }
}
