using System;
using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.PresentActions
{
    public class WaitAction : PresentAction
    {
        private float _delay;
        public WaitAction(float delay)
        {
            _delay = delay;
        }
        public override async UniTask Play(SequenceManager sequence)
        {
            var playSound = sequence.GetNextSkillSound();
            if (playSound == null || _delay <= SequenceManager.SkillSoundLead)
            {
                await UniTask.Delay(TimeSpan.FromSeconds(_delay));
                return;
            }

            double end = Time.timeAsDouble + _delay;
            await UniTask.Delay(TimeSpan.FromSeconds(_delay - SequenceManager.SkillSoundLead));
            playSound();
            if (Time.timeAsDouble < end)
                await UniTask.WaitUntil(() => Time.timeAsDouble >= end);
        }
    }
}
