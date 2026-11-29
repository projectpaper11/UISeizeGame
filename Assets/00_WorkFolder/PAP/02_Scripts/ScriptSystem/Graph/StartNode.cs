using XNode;

namespace MainSystems.ScriptSystem.Graph
{
    [DisallowMultipleNodes]
    [CreateNodeMenu("시작", -100)]
    [NodeTint("#2f5f3a")]
    [NodeWidth(140)]
    public class StartNode : Node
    {
        [Output(ShowBackingValue.Never, ConnectionType.Override, TypeConstraint.Strict)]
        public Flow next;

        public override object GetValue(NodePort port) => null;
    }
}
