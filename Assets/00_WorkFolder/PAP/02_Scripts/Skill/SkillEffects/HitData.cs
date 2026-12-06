using _00_WorkFolder.PAP._02_Scripts.Effect;
using _00_WorkFolder.PAP._02_Scripts.StatusEffects;
﻿using System;
using System.Collections.Generic;
using _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.DamageModifiers;
using _00_WorkFolder.PAP._02_Scripts.SO;
using MoreMountains.Feedbacks;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects
{
    [Serializable]
    public class HitData
    {
        public int fixedDamage = 0;
        public int percent = 100;
        [Min(0)] public int attackPercentPerAlliedSummon;
        public UnitDataSO countedSummonType;
        public float delay;
        public bool isDirection = true;
        public SkillImpactStyle impactStyle;
        public MMF_Player vfx;
        public AudioClip impactSound;
        public MMF_Player missVfx;
        public bool freeNextUseOnMiss;
        public AbstractStatusSO onHitStatus;
        public int onHitStacks;
        public UnitDataSO requiredAllyForOnHitStatus;
        // 상태효과 보정 전에 적용
        [SerializeReference] public List<AbstractDamageModifier> modifiers = new List<AbstractDamageModifier>();
        // 상태효과 보정 후, 실제로 피해를 주기 직전에 적용
        [SerializeReference] public List<AbstractDamageModifier> lastModifiers = new List<AbstractDamageModifier>();
    }
}
