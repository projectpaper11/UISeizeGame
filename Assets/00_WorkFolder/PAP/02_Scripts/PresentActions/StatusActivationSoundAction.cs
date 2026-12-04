using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using Cysharp.Threading.Tasks;
using Seize.Audio;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.PresentActions
{
    internal sealed class StatusActivationSoundAction : PresentAction
    {
        private readonly AudioClip _clip;

        public StatusActivationSoundAction(AudioClip clip)
        {
            _clip = clip;
        }

        public override UniTask Play(SequenceManager sequence)
        {
            var audio = SeizeAudio.Instance;
            if (audio)
                audio.PlayStatusActivation(_clip);

            return UniTask.CompletedTask;
        }
    }
}
