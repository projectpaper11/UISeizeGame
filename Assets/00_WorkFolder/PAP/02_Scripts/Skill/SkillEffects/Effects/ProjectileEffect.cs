using System;
using _00_WorkFolder.PAP._02_Scripts.Effect;
using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.PresentActions;
using DG.Tweening;
using MoreMountains.Feedbacks;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects
{
    [Serializable]
    public class ProjectileEffect : AbstractSkillEffect
    {

        public Projectile projectile;
        public float duration;
        public Ease easeType;
        
        
        
        public override bool Apply(EffectContext effectContext)
        {
            ProjectileAction action = new ProjectileAction(projectile, SequenceManager.Instance.UnitViews[effectContext.caster].transform.position,
                SequenceManager.Instance.UnitViews[effectContext.target].transform.position,duration,easeType);
            SequenceManager.Instance.Append(action);
            return true;
        }
    }
}