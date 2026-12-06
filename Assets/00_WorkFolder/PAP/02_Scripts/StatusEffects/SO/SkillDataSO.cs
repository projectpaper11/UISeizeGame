using System;
using System.Collections.Generic;
using _00_WorkFolder.PAP._02_Scripts.Effect;
using _00_WorkFolder.PAP._02_Scripts.Passive;
using _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.SO
{
    [Serializable]
    [CreateAssetMenu(fileName = "SkillData", menuName = "SO/Skill/SkillDataSO", order = 0)]
    public class SkillDataSO : ScriptableObject
    {
        public DeckTag deckTag;
        public string skillName;
        [TextArea(10,10)]public string skillDescription;
        public TargetType TargetType;
        public int Cost;
        public int skillCooldown;
        [Min(0)] public int battleUseLimit;
        public SkillImpactStyle impactStyle;
        public AudioClip castSound;
        [SerializeReference] public List<AbstractSkillEffect> beforeSoloEffects = new List<AbstractSkillEffect>();
        [SerializeReference] public List<AbstractSkillEffect> skillEffects;
        [SerializeReference] public List<AbstractSkillEffect> afterSoloEffects = new List<AbstractSkillEffect>();
    }
}
