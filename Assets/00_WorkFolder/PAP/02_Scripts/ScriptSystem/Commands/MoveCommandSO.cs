using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using MainSystems.WriteSystem;
using UnityEngine;

namespace MainSystems.ScriptSystem.Commands
{
    [CreateAssetMenu(fileName = "MoveCommand", menuName = "SO/Commands/MoveCommand", order = 0)]
    public class MoveCommandSO : AbstractSequenceCommandSO
    {
        public Vector3 targetPosition;
        public float duration;
        public Ease easeType = Ease.Linear;
        public override async UniTask ExecuteAsync(CutsceneCommandHandler player, SequenceInfo info, CancellationToken token)
        {
            player.Objects[info.Index].transform.DOMove(targetPosition, duration).ToUniTask().Forget();
            await player.NextSequence();
        }
    }
}