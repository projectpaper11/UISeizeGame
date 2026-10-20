using System;
using System.Collections.Generic;
using _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects;
using _00_WorkFolder.PAP._02_Scripts.StatusEffects;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.SO
{
    [Serializable]
    public class StatusEffectDict
    {
        public string Key;
        public AbstractStatusSO Effect;
    }
    [CreateAssetMenu(fileName = "StatusEffectDescriptionList", menuName = "SO/Main/StatusEffectDescriptionList", order = 0)]
    public class StatusEffectDescriptionList : ScriptableObject
    {
        public List<StatusEffectDict> StatusEffectDictionary;

        private void OnValidate()
        {
            if (StatusEffectDictionary == null) return;
            foreach (StatusEffectDict status in StatusEffectDictionary)
            {
                status.Key = status.Effect.GetType().Name.ToLower();
            }
        }
    }
}