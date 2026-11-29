using System;
using System.Threading;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using MainSystems.WriteSystem;
using UnityEngine;

namespace MainSystems.ScriptSystem.Commands
{
    [CreateAssetMenu(fileName = "IntervalCommand", menuName = "SO/Commands/IntervalCommand", order = 0)]
    public class IntervalCommandSO : AbstractSequenceCommandSO
    {
        public float interval;

        public override async UniTask ExecuteAsync(CutsceneCommandHandler player, SequenceInfo info, CancellationToken token)
        {
            await UniTask.Delay(TimeSpan.FromSeconds(interval));
            player.NextSequence().Forget();        }
    }
}