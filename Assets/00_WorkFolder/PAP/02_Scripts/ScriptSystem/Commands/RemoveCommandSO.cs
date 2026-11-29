using System.Threading;
using Cysharp.Threading.Tasks;
using MainSystems.WriteSystem;
using UnityEngine;

namespace MainSystems.ScriptSystem.Commands
{
    [CreateAssetMenu(fileName = "RemoveCommand", menuName = "SO/Commands/RemoveCommand", order = 0)]
    public class RemoveCommandSO : AbstractSequenceCommandSO
    {
        public override async UniTask ExecuteAsync(CutsceneCommandHandler player, SequenceInfo info, CancellationToken token)
        {
            await UniTask.Yield();
            player.RemoveObject(info.Index);
            await player.NextSequence();
        }
    }
}