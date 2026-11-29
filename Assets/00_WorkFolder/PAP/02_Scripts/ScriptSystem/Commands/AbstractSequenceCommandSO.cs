using System.Threading;
using Cysharp.Threading.Tasks;
using MainSystems.WriteSystem;
using UnityEngine;

namespace MainSystems.ScriptSystem.Commands
{
    public abstract class AbstractSequenceCommandSO : ScriptableObject
    {
        public abstract UniTask ExecuteAsync(CutsceneCommandHandler player, SequenceInfo info, CancellationToken token);
    }
}