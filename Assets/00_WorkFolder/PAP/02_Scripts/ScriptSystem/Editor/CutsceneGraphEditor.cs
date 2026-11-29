#if UNITY_EDITOR
using System;
using System.Linq;
using MainSystems.ScriptSystem;
using MainSystems.ScriptSystem.Commands;
using MainSystems.ScriptSystem.Graph;
using UnityEditor;
using UnityEngine;
using XNode;
using XNodeEditor;
using Object = UnityEngine.Object;

[NodeGraphEditor.CustomNodeGraphEditor(typeof(CutsceneGraph), "CutsceneGraph.Settings")]
public class CutsceneGraphEditor : NodeGraphEditor
{
    private const string CommandMenuRoot = "명령/";

    // CommandNode는 아래에서 SO 타입별 항목으로 따로 추가하므로 기본 목록에서는 숨긴다.
    public override string GetNodeMenuName(Type type)
    {
        if (type == typeof(CommandNode)) return null;
        if (!typeof(CutsceneGraph).Namespace.Equals(type.Namespace)) return null;
        return base.GetNodeMenuName(type);
    }

    public override void AddContextMenuItems(GenericMenu menu, Type compatibleType = null, NodePort.IO direction = NodePort.IO.Input)
    {
        Vector2 pos = NodeEditorWindow.current.WindowToGridPosition(Event.current.mousePosition);

        // AbstractSequenceCommandSO를 상속한 클래스를 새로 만들면 자동으로 여기에 나타난다.
        foreach (Type type in CommandGraphUtility.CommandTypes)
        {
            Type captured = type;
            menu.AddItem(new GUIContent(CommandMenuRoot + CommandGraphUtility.GetDisplayName(type)), false, () =>
            {
                CommandNode node = CreateCommandNode(captured, null, pos);
                if (node != null) NodeEditorWindow.current.AutoConnect(node);
            });
        }
        menu.AddItem(new GUIContent(CommandMenuRoot + "빈 노드 (기존 SO 연결용)"), false, () =>
        {
            CommandNode node = CreateCommandNode(null, null, pos);
            if (node != null) NodeEditorWindow.current.AutoConnect(node);
        });
        menu.AddSeparator("");
        var graph = (CutsceneGraph)target;
        menu.AddItem(new GUIContent("CutsceneSequence 불러오기..."), false,
                     () => CutsceneSequenceConverter.ImportWithPicker(graph));
        menu.AddItem(new GUIContent("CutsceneSequence로 내보내기..."), false,
                     () => CutsceneSequenceConverter.ExportWithPicker(graph));
        menu.AddSeparator("");
        base.AddContextMenuItems(menu, compatibleType, direction);
    }

    // 프로젝트 창의 명령 SO 에셋을 끌어다 놓으면 해당 SO를 공유 참조하는 노드가 생긴다.
    public override void OnDropObjects(Object[] objects)
    {
        Vector2 pos = NodeEditorWindow.current.WindowToGridPosition(Event.current.mousePosition);
        foreach (var command in objects.OfType<AbstractSequenceCommandSO>())
        {
            CreateCommandNode(null, command, pos);
            pos += new Vector2(30f, 30f);
        }
        // CutsceneSequence 에셋을 끌어다 놓으면 현재 흐름 끝에 이어 붙인다.
        foreach (var sequence in objects.OfType<CutsceneSequence>())
            CutsceneSequenceConverter.Import((CutsceneGraph)target, sequence);
    }

    public override Node CopyNode(Node original)
    {
        Node copy = base.CopyNode(original);
        // 내장 SO는 복제본도 자기만의 SO를 갖도록 함께 복사한다.
        if (copy is CommandNode node && CommandGraphUtility.IsEmbedded(node.CommandData))
            node.CommandData = CommandGraphUtility.Embed(Object.Instantiate(node.CommandData), target);
        return copy;
    }

    public override void RemoveNode(Node node)
    {
        AbstractSequenceCommandSO embedded = null;
        if (node is CommandNode commandNode && CommandGraphUtility.IsEmbeddedIn(commandNode.CommandData, target))
            embedded = commandNode.CommandData;

        base.RemoveNode(node);

        bool stillUsed = embedded != null && target.nodes.OfType<CommandNode>()
            .Any(n => n != null && n.CommandData == embedded);
        if (embedded != null && !stillUsed)
        {
            Undo.DestroyObjectImmediate(embedded);
            if (NodeEditorPreferences.GetSettings().autoSave) AssetDatabase.SaveAssets();
        }
    }

    private CommandNode CreateCommandNode(Type commandType, AbstractSequenceCommandSO shared, Vector2 pos)
    {
        var node = (CommandNode)CreateNode(typeof(CommandNode), pos);
        if (node == null) return null;

        Undo.RecordObject(node, "Create Command Node");
        if (shared != null)
        {
            node.CommandData = shared;
            node.name = shared.name;
        }
        else if (commandType != null)
        {
            var command = (AbstractSequenceCommandSO)ScriptableObject.CreateInstance(commandType);
            command.name = CommandGraphUtility.GetDisplayName(commandType);
            node.CommandData = CommandGraphUtility.Embed(command, target);
            node.name = command.name;
        }
        else node.name = "Command";

        EditorUtility.SetDirty(node);
        if (NodeEditorPreferences.GetSettings().autoSave) AssetDatabase.SaveAssets();
        return node;
    }
}

internal static class CommandGraphUtility
{
    public static Type[] CommandTypes => TypeCache.GetTypesDerivedFrom<AbstractSequenceCommandSO>()
        .Where(t => !t.IsAbstract && !t.IsGenericType)
        .OrderBy(t => t.Name)
        .ToArray();

    public static string GetDisplayName(Type type)
    {
        string name = type.Name;
        foreach (string suffix in new[] { "CommandSO", "SO", "Command" })
        {
            if (name.Length > suffix.Length && name.EndsWith(suffix))
            {
                name = name.Substring(0, name.Length - suffix.Length);
                break;
            }
        }
        return ObjectNames.NicifyVariableName(name);
    }

    /// <summary> 어떤 그래프 에셋 안에 서브에셋으로 들어있는 SO인지 (= 노드 전용 값) </summary>
    public static bool IsEmbedded(Object obj)
    {
        if (obj == null || !AssetDatabase.IsSubAsset(obj)) return false;
        return AssetDatabase.LoadMainAssetAtPath(AssetDatabase.GetAssetPath(obj)) is NodeGraph;
    }

    public static bool IsEmbeddedIn(Object obj, NodeGraph graph)
    {
        if (obj == null || graph == null || !AssetDatabase.IsSubAsset(obj)) return false;
        return AssetDatabase.GetAssetPath(obj) == AssetDatabase.GetAssetPath(graph);
    }

    public static T Embed<T>(T obj, NodeGraph graph) where T : ScriptableObject
    {
        obj.name = obj.name.Replace("(Clone)", "").Trim();
        // 프로젝트 창에서 그래프 하위에 SO가 잔뜩 보이지 않도록 숨긴다.
        obj.hideFlags = HideFlags.HideInHierarchy;
        if (!string.IsNullOrEmpty(AssetDatabase.GetAssetPath(graph))) AssetDatabase.AddObjectToAsset(obj, graph);
        Undo.RegisterCreatedObjectUndo(obj, "Embed Command");
        return obj;
    }

    /// <summary> 노드 색상: 타입 이름으로 자동 결정되므로 새 명령도 고유한 색을 갖는다. </summary>
    public static Color GetTint(Type type)
    {
        if (type == null) return new Color(0.3f, 0.3f, 0.3f);
        // string.GetHashCode는 실행마다 달라질 수 있어 고정 해시(FNV-1a)를 쓴다.
        uint hash = 2166136261;
        foreach (char c in type.FullName) hash = (hash ^ c) * 16777619;
        float hue = hash % 360 / 360f;
        return Color.HSVToRGB(hue, 0.45f, 0.42f);
    }
}
#endif
