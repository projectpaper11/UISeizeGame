using System;
using System.Collections.Generic;
using System.Linq;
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
        [Min(0)] public int maxActivePerCaster;
        public MMF_Player player;
        public MMF_Player arrivalFeedback;
        public float entranceDelay;
        public float entranceDuration;
        public float entranceHeight;

        public override bool CanUse(Unit.Unit caster)
        {
            var battle = BattleSetup.Instance;
            if (caster == null || !battle)
                return false;

            if (!HasRoomUnderLimit(caster))
            {
                NotifyUI.Instance.ShowNotify(NotifyTexts.RandomRollStrings(NotifyTexts.MaxSummonNotify), SequenceManager.Instance.UnitViews[caster].transform.position);
                return false;
            }

            if (battle.CanSummon(unitData, caster.CurrentTeam))
                return true;

            NotifyUI.Instance.ShowNotify(NotifyTexts.RandomRollStrings(NotifyTexts.MaxUnitNotify), SequenceManager.Instance.UnitViews[caster].transform.position);
            return false;
        }

        public override bool Apply(EffectContext effectContext)
        {
            var caster = effectContext.caster;
            var battle = BattleSetup.Instance;
            if (caster == null || !battle || !HasRoomUnderLimit(caster) ||
                !battle.TrySummon(unitData, caster.CurrentTeam, out var unit))
                return false;

            unit.Summoner = caster;
            unit.SummonedOnTurn = TurnManager.Instance.CurrentTurn;
            var sequence = SequenceManager.Instance;
            var view = sequence.UnitViews[unit];
            FeedbackAction arrival = null;
            if (arrivalFeedback && sequence.UnitViews.TryGetValue(caster, out var casterView))
                arrival = new FeedbackAction(arrivalFeedback, casterView.transform, casterView.transform.rotation);
            if (player)
                sequence.Append(new FeedbackAction(player, view.transform.position, Quaternion.identity));
            if (entranceDuration > 0f)
                sequence.Append(view.PrepareSummonEntrance(entranceDelay, entranceDuration, entranceHeight, arrival));

            unit.TriggerPassives(PassiveTrigger.OnBattleStarted, new PassiveContext());
            if (arrival != null)
                sequence.Append(arrival);
            if (sequence.UnitViews.TryGetValue(unit, out view))
                view.StatusFrameView.Refresh(unit.StatusInstances);
            return true;
        }

        private const int MaxSummonsPerCaster = 2;

        private bool HasRoomUnderLimit(Unit.Unit caster) =>
            GetLivingAlliedSummons(caster, onlyOwnedSummons: true).Count() < MaxSummonsPerCaster &&
            (maxActivePerCaster == 0 || GetLivingSummons(caster, unitData).Count() < maxActivePerCaster);

        internal static IEnumerable<Unit.Unit> GetLivingSummons(Unit.Unit caster, UnitDataSO data) =>
            GetLivingAlliedSummons(caster, onlyOwnedSummons: true).Where(unit => unit.Data == data);

        internal static IEnumerable<Unit.Unit> GetLivingAlliedSummons(Unit.Unit caster, bool onlyOwnedSummons = false)
        {
            var turn = TurnManager.Instance;
            if (caster == null || !turn)
                return Enumerable.Empty<Unit.Unit>();

            return turn.GetUnits(caster.CurrentTeam, true).Where(unit =>
                unit.Summoner != null && unit.Health > 0 && !unit.IsDead &&
                (!onlyOwnedSummons || unit.Summoner == caster));
        }
    }
}
