using System.Collections;
using System.Threading;
using Cysharp.Threading.Tasks;
using MainSystems.WriteSystem;
using UnityEngine;

namespace MainSystems.ScriptSystem.Commands
{
    [CreateAssetMenu(fileName = "SpawnCommand", menuName = "SO/Commands/SpawnCommand", order = 0)]
    public class SpawnCommandSO : AbstractSequenceCommandSO
    {
        [SerializeField] private GameObject spawnPrefab;
        public override async UniTask ExecuteAsync(CutsceneCommandHandler player, SequenceInfo info, CancellationToken token)
        {
            await UniTask.Yield();
            player.AddObject(spawnPrefab, info.Index);
            await player.NextSequence();
        }
    }
}