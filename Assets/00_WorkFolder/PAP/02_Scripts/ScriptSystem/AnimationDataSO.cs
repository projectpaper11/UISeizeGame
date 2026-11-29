using System;
using UnityEngine;

namespace MainSystems.WriteSystem
{
    [CreateAssetMenu(fileName = "AnimationData", menuName = "SO/Data/AnimData", order = 0)]
    public class AnimationDataSO : ScriptableObject
    {
        public string AnimationName;
        public int AnimHash;

        private void OnValidate()
        {
            if (!string.IsNullOrEmpty(this.AnimationName))
            {
                AnimHash = Animator.StringToHash(this.AnimationName);
            }
        }
    }
}