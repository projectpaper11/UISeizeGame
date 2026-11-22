using System;
using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.Passive;
using _00_WorkFolder.PAP._02_Scripts.PresentActions;
using _00_WorkFolder.PAP._02_Scripts.SO;
using _00_WorkFolder.PAP._02_Scripts.UI;
using MoreMountains.Feedbacks;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects
{
    [Serializable]
    public class SummonUnitEffect : AbstractSkillEffect
    {
        public UnitDataSO unitData;
        public MMF_Player player;
        public float entranceDelay;
        public float entranceDuration;
        public float entranceHeight;

        public override bool CanUse(Unit.Unit caster)
        {
            var battle = BattleSetup.Instance;
            if (caster != null && battle && battle.CanSummon(unitData, caster.CurrentTeam))
            {
                return true;
            }
            NotifyUI.Instance.ShowNotify(NotifyTexts.RandomRollStrings(NotifyTexts.MaxUnitNotify), SequenceManager.Instance.UnitViews[caster!].transform.position);
            return false;
        }

        public override bool Apply(EffectContext effectContext)
        {
            var battle = BattleSetup.Instance;
            if (!battle || !battle.TrySummon(unitData, effectContext.caster.CurrentTeam, out var unit))
                return false;

            var sequence = SequenceManager.Instance;
            var view = sequence.UnitViews[unit];
            if (player)
                sequence.Append(new FeedbackAction(player, view.transform.position, Quaternion.identity));
            if (entranceDuration > 0f)
                sequence.Append(view.PrepareSummonEntrance(entranceDelay, entranceDuration, entranceHeight));

            unit.TriggerPassives(PassiveTrigger.OnBattleStarted, new PassiveContext());
            if (sequence.UnitViews.TryGetValue(unit, out view))
                view.StatusFrameView.Refresh(unit.StatusInstances);
            return true;
        }
    }
}
