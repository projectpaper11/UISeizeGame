using System.Threading;
using Cysharp.Threading.Tasks;
using MainSystems.WriteSystem;
using UnityEngine;

namespace MainSystems.ScriptSystem.Commands
{
    [CreateAssetMenu(fileName = "OpenCommand", menuName = "SO/Commands/OpenCommandSO", order = 0)]
    public class OpenCommandSO : AbstractSequenceCommandSO
    {
        public override async UniTask ExecuteAsync(CutsceneCommandHandler player, SequenceInfo info, CancellationToken token)
        {
            player.OpenDialogue();
            await UniTask.Yield();
        }
    }
}