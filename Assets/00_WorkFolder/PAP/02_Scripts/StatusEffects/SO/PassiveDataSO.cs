using System;
using System.Collections.Generic;
using _00_WorkFolder.PAP._02_Scripts.Passive;
using _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects;
using UnityEngine;
using UnityEngine.Serialization;

namespace _00_WorkFolder.PAP._02_Scripts.SO
{
    [System.Serializable]
    public class PassiveDataTrigger
    {
        public PassiveTrigger Trigger;
        [FormerlySerializedAs("Target")] public TargetType targetType;
        [SerializeReference] public List<AbstractSkillEffect> Effects = new List<AbstractSkillEffect>();
    }
    [Serializable]
    [CreateAssetMenu(fileName = "PassiveData", menuName = "SO/Passive/PassiveDataSO", order = 0)]
    public class PassiveDataSO : ScriptableObject
    {
        public DeckTag deckTag;
        public string PassiveName;
        [TextArea(10,10)]public string Description;
        public Sprite Portrait;

        [Header("Trigger")] 
        public List<PassiveDataTrigger> dataTrigger = new List<PassiveDataTrigger>();
    }
}