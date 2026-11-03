using System;
using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.PresentActions;
using _00_WorkFolder.PAP._02_Scripts.Unit;
using MoreMountains.Feedbacks;
using Unity.Mathematics;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects
{
    [Serializable]
    public class FeedbackDirectionEffect : AbstractSkillEffect
    {
        public float speed = 1;
        public MMF_Player player;
        public override bool Apply(EffectContext effectContext)
        {
            UnitView view = SequenceManager.Instance.UnitViews[effectContext.target];
            
            Vector2 dir = (Vector2)view.transform.position - (Vector2)SequenceManager.Instance.UnitViews[effectContext.caster].transform.position;
            
            FeedbackAction effect = new FeedbackAction(player, 
                SequenceManager.Instance.UnitViews[effectContext.caster].transform.position,
                Quaternion.Euler(new Vector3(0,0,Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 90)));
            SequenceManager.Instance.Append(effect);
            return true;
        }
    }
}