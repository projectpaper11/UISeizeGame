using System;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.StatusEffects
{
    public abstract class AbstractStatusSO : ScriptableObject
    {
        public string EffectName;
        public abstract string GetDescription(StatusInstance inst);
        public abstract string DefaultDescription();
        public Sprite EffectIcon;
        [SerializeField] private AudioClip activationSound;
        public AudioClip ActivationSound => activationSound;
        public int MaxStack = 99;
        public virtual bool ShowMaxStackInDescription => true;
        public bool Temp;
        public bool IsDebuff;

        public virtual void OnBattleStart(StatusContext ctx) {}
        public virtual void OnTurnStart(StatusContext ctx) {}
        public virtual void OnTurnEnd(StatusContext ctx) {}
        public virtual void OnDamaged(StatusContext ctx) {}
        public virtual void OnSkillUsed(StatusContext ctx) {}
        public virtual void OnHit(StatusContext ctx) {}
        public virtual void OnTakeDamage(StatusContext ctx) {}
        public virtual void OnBuffAdded(StatusContext ctx) {}
        public virtual void OnBuffRemoved(StatusContext ctx) {}
        

        public virtual void ModifierTakeDamage(StatusContext ctx, int currentDamage, out int damage)
        {
            damage = currentDamage;
        }
        
        public virtual void ModifierDamage(StatusContext ctx, int currentDamage, out int damage)
        {
            damage = currentDamage;
        }
        
        public virtual void AfterModifierTakeDamage(StatusContext ctx, int currentDamage, out int damage)
        {
            damage = currentDamage;
        }
        
        public virtual void AfterModifierDamage(StatusContext ctx, int currentDamage, out int damage)
        {
            damage = currentDamage;
        }
        public virtual void OnStackChanged(StatusContext ctx) {}

        
    }
}
