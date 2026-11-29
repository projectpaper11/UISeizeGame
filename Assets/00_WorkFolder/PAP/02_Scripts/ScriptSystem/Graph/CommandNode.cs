using MainSystems.ScriptSystem.Commands;
using MainSystems.WriteSystem;
using XNode;

namespace MainSystems.ScriptSystem.Graph
{
    /// <summary>
    /// 명령 하나를 담는 노드. CommandData는 그래프 안에 내장된 SO(노드 전용)이거나
    /// 프로젝트의 공유 SO 에셋일 수 있다.
    /// </summary>
    public class CommandNode : Node
    {
        [Input(ShowBackingValue.Never, ConnectionType.Multiple, TypeConstraint.Strict)]
        public Flow prev;

        [Output(ShowBackingValue.Never, ConnectionType.Override, TypeConstraint.Strict)]
        public Flow next;

        public AbstractSequenceCommandSO CommandData;
        public SequenceInfo Info;

        public Command ToCommand() => new Command { CommandData = CommandData, Info = Info };

        public override object GetValue(NodePort port) => null;
    }
}
