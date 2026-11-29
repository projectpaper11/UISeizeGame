using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using MainSystems.WriteSystem;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace MainSystems.ScriptSystem.Commands
{
    [CreateAssetMenu(fileName = "ScreenEffectCommand", menuName = "SO/Commands/ScreenEffectCommand", order = 0)]
    public class FullScreenEffectCommandSO : AbstractSequenceCommandSO
    {
        public ScriptableRendererData rendererData;
        public string featureName = "ScreenWave";

        public override async UniTask ExecuteAsync(CutsceneCommandHandler player, SequenceInfo info, CancellationToken token)
        {
            await UniTask.Yield();
            if (rendererData == null) return;
            foreach (var feature in rendererData.rendererFeatures)
            {
                if (feature != null && feature.name == featureName)
                {
                    feature.SetActive(info.Enable);
                    break;
                }
            }
            await player.NextSequence();
        }
    }
}