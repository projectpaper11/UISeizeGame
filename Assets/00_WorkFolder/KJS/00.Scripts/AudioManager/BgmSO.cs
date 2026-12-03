
using System.Collections.Generic;
using UnityEngine;

namespace _00_WorkFolder.KJS._00.Scripts.AudioManager
{
    [CreateAssetMenu(fileName = "BgmSO", menuName = "SO/Bgm", order = 0)]
    public class BgmSO : ScriptableObject
    {
        public List<AudioClip> bgmClipList = new List<AudioClip>();
        public Dictionary<string, AudioClip> bgmClipDict = new Dictionary<string, AudioClip>();

        public void Init()
        {
            bgmClipDict?.Clear();
            if (bgmClipList == null)
                return;
            
            for (int i = 0; i < bgmClipList.Count; i++)
            {
                if (bgmClipList[i] == null)
                    continue;
                    
                bgmClipDict.Add(bgmClipList[i].name, bgmClipList[i]);
            }
        }
    }
}