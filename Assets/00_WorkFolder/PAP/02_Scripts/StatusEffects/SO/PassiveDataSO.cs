using System.Collections.Generic;
using _00_WorkFolder.PAP._02_Scripts.Passive;
using _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.SO
{
    [CreateAssetMenu(fileName = "PassiveData", menuName = "SO/Passive/PassiveDataSO", order = 0)]
    public class PassiveDataSO : ScriptableObject
    {
        public string PassiveName;
        [TextArea(10,10)]public string Description;
        public Sprite Portrait;

        [Header("Trigger")] 
        public PassiveTrigger Trigger;
        public PassiveTarget Target;
        [SerializeReference] public List<AbstractSkillEffect> Effects;
    }
}