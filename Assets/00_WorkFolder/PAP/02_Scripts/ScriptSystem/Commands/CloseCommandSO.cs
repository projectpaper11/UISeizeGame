using System.Threading;
using Cysharp.Threading.Tasks;
using MainSystems.WriteSystem;
using UnityEngine;

namespace MainSystems.ScriptSystem.Commands
{
    [CreateAssetMenu(fileName = "CloseCommand", menuName = "SO/Commands/CloseCommand", order = 0)]
    public class CloseCommandSO : AbstractSequenceCommandSO
    {
        public override async UniTask ExecuteAsync(CutsceneCommandHandler player, SequenceInfo info, CancellationToken token)
        {
            player.CloseDialogue();
            player.OnEndCutscene?.Invoke();
            await UniTask.Yield();
        }
    }
}