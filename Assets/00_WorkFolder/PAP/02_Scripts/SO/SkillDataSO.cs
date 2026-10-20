using System.Collections.Generic;
using _00_WorkFolder.PAP._02_Scripts.Passive;
using _00_WorkFolder.PAP._02_Scripts.Skill;
using _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.SO
{
    [CreateAssetMenu(fileName = "SkillData", menuName = "SO/Skill/SkillDataSO", order = 0)]
    public class SkillDataSO : ScriptableObject
    {
        public string skillName;
        [TextArea(10,10)]public string skillDescription;
        public SkillAction SkillAction;
        public SkillType SkillType;
        public TargetType TargetType;
        public int Cost;
        [SerializeReference] public List<AbstractSkillEffect> skillEffects;
    }
}