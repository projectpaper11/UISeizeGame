namespace _00_WorkFolder.PAP._02_Scripts.Passive
{
    public enum PassiveTrigger
    {
        OnBattleStarted,
        OnTurnStarted,
        OnTurnEnd,
        OnHit,
        OnDamaged,
        OnRemoveStack,
        OnInflictStatus,
        OnTakeInflictStatus,
        OnChangeStatus = 8,
        OnBleedingTriggered = 9,
        OnAfterSkillUsed = 10,
        OnAfterBeingHit = 11,
        OnAttackMiss = 12,
        OnHealthLost = 13,
        OnAlliedSummonLost = 14,
        OnComboChanged = 15,
        OnAlliedSummonHit = 16,
        OnDeath = 17,
    }
}
