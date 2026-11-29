using System.Collections;
using System.Threading;
using Cysharp.Threading.Tasks;
using MainSystems.ScriptSystem.Commands;
using MainSystems.WriteSystem;
using UnityEngine;

namespace MainSystems.ScriptSystem
{
    [CreateAssetMenu(fileName = "AnimateCommand", menuName = "SO/Commands/AnimateCommand", order = 0)]
    public class AnimateCommandSO : AbstractSequenceCommandSO
    {
        public AnimationDataSO AnimationData;
        public override async UniTask ExecuteAsync(CutsceneCommandHandler player, SequenceInfo info, CancellationToken token)
        {
            await UniTask.Yield();
            player.Objects[info.Index].GetComponent<Animator>().CrossFade(AnimationData.AnimHash,0.3f);
            player.NextSequence().Forget();
        }
    }
}