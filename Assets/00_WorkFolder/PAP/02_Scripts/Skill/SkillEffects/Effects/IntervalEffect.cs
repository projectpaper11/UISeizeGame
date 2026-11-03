using System;
using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.PresentActions;
using _00_WorkFolder.PAP._02_Scripts.Unit;
using MoreMountains.Feedbacks;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects
{
    [Serializable]
    public class IntervalEffect : AbstractSkillEffect
    {
        public float speed = 1;
        public float interval;
        public override bool Apply(EffectContext effectContext)
        {
            SequenceManager.Instance.AppendInterval(interval * 1/speed);
            return true;
        }
    }
}