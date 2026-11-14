using System;
using System.Linq;
using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects;
using _00_WorkFolder.PAP._02_Scripts.SO;
using _00_WorkFolder.PAP._02_Scripts.StatusEffects;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.Passive.PassiveOnlyEffect
{
    [Serializable]
    public class RequirePlaceCharacter : AbstractSkillEffect
    {
        public UnitDataSO targetUnitData;

        public override bool Apply(EffectContext effectContext)
        {
            return TurnManager.Instance.GetUnits(effectContext.target.CurrentTeam, true).Any(x => x.Data == targetUnitData);
        }
    }
}