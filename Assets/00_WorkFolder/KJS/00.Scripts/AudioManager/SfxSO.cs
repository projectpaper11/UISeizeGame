
using System.Collections.Generic;
using UnityEngine;

namespace _00_WorkFolder.KJS._00.Scripts.AudioManager
{
    [CreateAssetMenu(fileName = "SfxSO", menuName = "SO/Sfx", order = 0)]
    public class SfxSO : ScriptableObject
    {
        public List<AudioClip> sfxClipList = new List<AudioClip>();
        public Dictionary<string, AudioClip> sfxDict = new();

        public void Init()
        {
            sfxDict?.Clear();

            if (sfxClipList == null)
                return;
            
            for (int i = 0; i < sfxClipList.Count; i++)
            {
                if(sfxClipList[i] == null)
                    continue;
                sfxDict.Add(sfxClipList[i].name, sfxClipList[i]);
            }
        }
    }
}