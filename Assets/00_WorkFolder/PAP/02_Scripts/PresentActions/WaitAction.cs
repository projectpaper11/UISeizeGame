using System;
using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using Cysharp.Threading.Tasks;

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
            await UniTask.Delay(TimeSpan.FromSeconds(_delay));
        }
    }
}