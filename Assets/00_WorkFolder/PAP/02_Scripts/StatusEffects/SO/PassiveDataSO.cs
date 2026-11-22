using System;
using System.Collections.Generic;
using _00_WorkFolder.PAP._02_Scripts.Passive;
using _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects;
using UnityEngine;
using UnityEngine.Serialization;
using Scriptables.Styles;
using Scriptables.Animations.Appearances._Core;
using Scriptables.Animations.Appearances.Built_in;

namespace _00_WorkFolder.PAP._02_Scripts.SO
{
    // [Serializable] 이 없으면 인스펙터에 안 나오고 저장도 안 된다.
    // struct 면 foreach 로 꺼낸 값이 복사본이라 에디터에서 Effects 를 넣기 어려워서 class 로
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
        public string PassiveName;
        [TextArea(10,10)]public string Description;
        public Sprite Portrait;

        [Header("Trigger")] 
        public List<PassiveDataTrigger> dataTrigger = new List<PassiveDataTrigger>();
    }
}