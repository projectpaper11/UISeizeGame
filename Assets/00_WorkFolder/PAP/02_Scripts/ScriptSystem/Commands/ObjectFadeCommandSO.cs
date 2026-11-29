using System.Threading.Tasks;
using TMPro;
using UnityEngine.UIElements.Experimental;
using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using MainSystems.WriteSystem;
using UnityEngine;
using UnityEngine.UI;

namespace MainSystems.ScriptSystem.Commands
{
    [CreateAssetMenu(fileName = "FadeCommand", menuName = "SO/Commands/FadeCommand", order = 0)]
    public class ObjectFadeCommandSO : AbstractSequenceCommandSO
    {
        public float duration;
        [Range(0f,1f)]public float targetValue = 0f;
        public Ease fadeEase = Ease.Linear;
        public override async UniTask ExecuteAsync(CutsceneCommandHandler player, SequenceInfo info, CancellationToken token)
        {
            GameObject target = player.Objects[info.Index];
            Graphic[] targetGraphic = target.GetComponentsInChildren<Graphic>();
            if (targetGraphic.Length >= 1)
            {
                foreach (Graphic graphic in targetGraphic)
                {
                    graphic.DOFade(targetValue, duration).SetEase(fadeEase).ToUniTask().Forget();
                }
            }
            await player.NextSequence();        
        }
    }
}