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
    }
}
