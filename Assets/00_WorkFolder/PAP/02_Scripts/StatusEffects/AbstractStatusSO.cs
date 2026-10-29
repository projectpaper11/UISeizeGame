using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.StatusEffects
{
    public abstract class AbstractStatusSO : ScriptableObject
    {
        public string EffectName;
        public abstract string GetDescription(StatusInstance inst);
        public abstract string DefaultDescription();
        public Sprite EffectIcon;
        public int MaxStack = 99;
        public bool Temp;
        public bool IsDeBuff { get; private set; }

        public virtual void OnBattleStart(StatusContext ctx) {}
        public virtual void OnTurnStart(StatusContext ctx) {}
        public virtual void OnTurnEnd(StatusContext ctx) {}
        public virtual void OnDamaged(StatusContext ctx) {}
        public virtual void OnHit(StatusContext ctx) {}
        public virtual void OnBuffAdded(StatusContext ctx) {}
        public virtual void OnBuffRemoved(StatusContext ctx) {}

        public virtual void ModifierTakeDamage(StatusContext ctx, out int damage)
        {
            damage = ctx.Damage;
        }
        
        public virtual void ModifierDamage(StatusContext ctx, out int damage)
        {
            damage = ctx.Damage;
        }

        public virtual void ModifierDamageMultiplier(StatusContext ctx, out int damage)
        {
            damage = ctx.Damage;
        }

        public virtual void ModifierTakeDamageMultiplier(StatusContext ctx, out int damage)
        {
            damage = ctx.Damage;
        }
        public virtual void OnStackChanged(StatusContext ctx) {}

        
    }
}