using System;
using System.Collections.Generic;
using MainSystems.ScriptSystem.Commands;
using MainSystems.WriteSystem;
using UnityEngine;

namespace MainSystems.ScriptSystem
{
    [Serializable]
    public struct Command
    {
        public AbstractSequenceCommandSO CommandData;
        public SequenceInfo Info;
    }
    [CreateAssetMenu(fileName = "CutsceneSequence", menuName = "SO/CutsceneSequence", order = 0)]
    public class CutsceneSequence : ScriptableObject
    {
        public List<Command> Commands = new List<Command>();
    }
}