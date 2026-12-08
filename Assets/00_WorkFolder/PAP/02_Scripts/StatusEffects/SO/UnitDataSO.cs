using System;
using System.Collections.Generic;
using _00_WorkFolder.PAP._02_Scripts.Effect;
using MoreMountains.Feedbacks;
using UnityEngine;
using _00_WorkFolder.PAP._02_Scripts.StatusEffects.SO;

namespace _00_WorkFolder.PAP._02_Scripts.SO
{
    [Serializable]
    [CreateAssetMenu(fileName = "UnitData", menuName = "SO/Data/UnitData", order = 0)]
    public class UnitDataSO : ScriptableObject
    {
        public int health;
        public int damage;
        public int cost;
        public string unitName;
        public UnitProfile profile;
        public List<SkillDataSO> skillDatas = new();
        public List<PassiveDataSO> passiveDatas = new();
        public bool isMain = false;
        public bool knockbackImmune;
        public AudioClip bgmClip;

        [Header("Behind")] 
        public string behindName;
        [TextArea(10, 10)] public string behindDescription;
        public MMF_Player OpenEffect;
    }
}