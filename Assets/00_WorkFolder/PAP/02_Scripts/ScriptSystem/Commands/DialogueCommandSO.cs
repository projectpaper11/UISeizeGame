using System;
using System.Collections;
using System.Threading;
using Cysharp.Threading.Tasks;
using MainSystems.ScriptSystem.Commands;
using MainSystems.WriteSystem;
using UnityEngine;

namespace MainSystems.ScriptSystem
{
    [CreateAssetMenu(fileName = "DialogueCommand", menuName = "SO/Commands/DialogueCommand")]
    public class DialogueCommandSO : AbstractSequenceCommandSO
    {
        public string Name;
        [TextArea(20,50)] public string DialogueText;
        public override async UniTask ExecuteAsync(CutsceneCommandHandler player, SequenceInfo info , CancellationToken token)
        {
            player.nameText.SetText(Name);
            player.writer.ShowText(DialogueText);
            await UniTask.Yield();
        }
    }
}