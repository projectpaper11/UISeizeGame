using System;
using MoreMountains.Feedbacks;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.Skill
{
    [Serializable]
    public class SkillAction
    {
        public SkillMotion motion;
        public SkillTarget targetting;
        public MMF_Player meleeVFX;
        public float impactTime;
        public GameObject projectileVFX;
    }
}