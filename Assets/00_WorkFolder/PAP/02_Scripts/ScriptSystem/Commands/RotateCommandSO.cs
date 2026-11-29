using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using MainSystems.WriteSystem;
using UnityEngine;

namespace MainSystems.ScriptSystem.Commands
{
    [CreateAssetMenu(fileName = "RotateCommand", menuName = "SO/Commands/RotateCommandSO")]
    public class RotateCommandSO : AbstractSequenceCommandSO
    {
        public Vector3 eulerAngles;
        public float duration;
        public Ease easeType = Ease.Linear; 
        public override async UniTask ExecuteAsync(CutsceneCommandHandler player, SequenceInfo info, CancellationToken token)
        {
            player.Objects[info.Index].transform.DORotate(eulerAngles, duration).SetEase(easeType).ToUniTask().Forget();
            await player.NextSequence();
        }
    }
}