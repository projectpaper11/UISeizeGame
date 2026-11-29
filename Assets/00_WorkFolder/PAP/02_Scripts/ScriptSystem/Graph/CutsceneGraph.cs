using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using XNode;

namespace MainSystems.ScriptSystem.Graph
{
    /// <summary> 노드 사이 실행 순서를 잇는 흐름 포트 타입. 값은 없다. </summary>
    [Serializable]
    public struct Flow { }

    [CreateAssetMenu(fileName = "CutsceneGraph", menuName = "SO/CutsceneGraph", order = 1)]
    [RequireNode(typeof(StartNode))]
    public class CutsceneGraph : NodeGraph
    {
        /// <summary> Start 노드에서 Next 연결을 따라가며 실행할 명령 목록을 만든다. </summary>
        public List<Command> BuildCommands()
        {
            var result = new List<Command>();
            StartNode start = nodes.OfType<StartNode>().FirstOrDefault();
            if (start == null)
            {
                Debug.LogWarning($"[{name}] Start 노드가 없습니다.", this);
                return result;
            }

            var visited = new HashSet<Node>();
            NodePort port = start.GetOutputPort(nameof(StartNode.next));
            while (port != null && port.Connection != null)
            {
                if (!(port.Connection.node is CommandNode node)) break;
                if (!visited.Add(node))
                {
                    Debug.LogWarning($"[{name}] '{node.name}' 노드에서 순환 연결이 감지되어 중단합니다.", this);
                    break;
                }

                if (node.CommandData != null) result.Add(node.ToCommand());
                else Debug.LogWarning($"[{name}] '{node.name}' 노드에 명령 SO가 없어 건너뜁니다.", this);

                port = node.GetOutputPort(nameof(CommandNode.next));
            }
            return result;
        }
    }
}
