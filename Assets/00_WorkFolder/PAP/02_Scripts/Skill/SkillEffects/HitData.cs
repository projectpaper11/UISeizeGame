using System;
using System.Collections.Generic;
using _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.DamageModifiers;
using MoreMountains.Feedbacks;

namespace _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects
{
    [Serializable]
    public class HitData
    {
        public int percent = 100;
        public float delay;
        public bool isDirection = true;
        public MMF_Player vfx;
        public List<AbstractDamageModifier> modifiers = new List<AbstractDamageModifier>();
    }
}