#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using System.Linq;
using MainSystems.ScriptSystem;
using MainSystems.ScriptSystem.Commands;
using MainSystems.ScriptSystem.Graph;
using UnityEditor;
using UnityEngine;
using XNode;
using XNodeEditor;
using Object = UnityEngine.Object;

/// <summary> CutsceneSequence(리스트) ↔ CutsceneGraph(노드) 변환 </summary>
internal static class CutsceneSequenceConverter
{
    private const float ColumnGap = 360f;
    private const float RowGap = 420f;
    private const int NodesPerRow = 6;

    // ── 불러오기: Sequence → Graph ─────────────────────────────────────────

    /// <summary> 시퀀스의 명령들을 그래프의 현재 흐름 끝에 이어 붙인다. 명령 SO는 공유 참조로 연결된다. </summary>
    public static int Import(CutsceneGraph graph, CutsceneSequence sequence)
    {
        if (graph == null || sequence == null) return 0;

        Undo.RecordObject(graph, "Import CutsceneSequence");
        StartNode start = graph.nodes.OfType<StartNode>().FirstOrDefault();
        if (start == null)
        {
            start = graph.AddNode<StartNode>();
            start.name = "Start";
            AddToGraphAsset(start, graph);
        }

        Node tail = FindTail(start);
        Undo.RecordObject(tail, "Import CutsceneSequence");
        NodePort previous = tail.GetOutputPort(tail is StartNode ? nameof(StartNode.next) : nameof(CommandNode.next));

        // 기존 노드와 겹치지 않도록 맨 아래 줄 밑에서부터 배치한다.
        Vector2 origin = tail == start
            ? start.position + new Vector2(220f, 0f)
            : new Vector2(start.position.x + 220f, graph.nodes.Max(n => n.position.y) + RowGap);

        for (int i = 0; i < sequence.Commands.Count; i++)
        {
            Command command = sequence.Commands[i];
            var node = graph.AddNode<CommandNode>();
            node.CommandData = command.CommandData;
            node.Info = command.Info;
            node.name = command.CommandData != null ? command.CommandData.name : "Command";
            node.position = origin + new Vector2(i % NodesPerRow * ColumnGap, i / NodesPerRow * RowGap);
            AddToGraphAsset(node, graph);

            previous.Connect(node.GetInputPort(nameof(CommandNode.prev)));
            previous = node.GetOutputPort(nameof(CommandNode.next));
        }

        EditorUtility.SetDirty(graph);
        AssetDatabase.SaveAssets();
        NodeEditorWindow.RepaintAll();
        return sequence.Commands.Count;
    }

    public static void ImportWithPicker(CutsceneGraph graph)
    {
        string folder = Path.GetDirectoryName(AssetDatabase.GetAssetPath(graph));
        string absolute = EditorUtility.OpenFilePanel("CutsceneSequence 불러오기", folder, "asset");
        if (string.IsNullOrEmpty(absolute)) return;

        var sequence = AssetDatabase.LoadAssetAtPath<CutsceneSequence>(ToProjectPath(absolute));
        if (sequence == null)
        {
            EditorUtility.DisplayDialog("불러오기 실패", "프로젝트 안의 CutsceneSequence 에셋을 선택하세요.", "확인");
            return;
        }
        int count = Import(graph, sequence);
        Debug.Log($"[{graph.name}] '{sequence.name}'에서 명령 {count}개를 불러왔습니다.", graph);
    }

    public static CutsceneGraph CreateGraphFrom(CutsceneSequence sequence)
    {
        string sourcePath = AssetDatabase.GetAssetPath(sequence);
        string path = AssetDatabase.GenerateUniqueAssetPath(Path.ChangeExtension(sourcePath, null) + "_Graph.asset");

        // Start 노드를 먼저 넣고 저장해야 임포터가 Start 노드를 중복 생성하지 않는다.
        var graph = ScriptableObject.CreateInstance<CutsceneGraph>();
        var start = graph.AddNode<StartNode>();
        start.name = "Start";
        AssetDatabase.CreateAsset(graph, path);
        AssetDatabase.AddObjectToAsset(start, graph);

        Import(graph, sequence);
        return graph;
    }

    // ── 내보내기: Graph → Sequence ─────────────────────────────────────────

    /// <summary>
    /// 그래프의 실행 순서대로 CutsceneSequence를 만든다(이미 있으면 내용을 덮어쓴다).
    /// 노드 전용 SO는 '시퀀스이름_Commands' 폴더에 별도 에셋으로 복사된다.
    /// </summary>
    public static CutsceneSequence Export(CutsceneGraph graph, string path)
    {
        List<Command> commands = graph.BuildCommands();
        string folder = Path.ChangeExtension(path, null) + "_Commands";

        // 이전 내보내기로 생성된 SO 정리. 그래프가 공유 참조 중인 에셋은 지우지 않는다.
        var usedByGraph = new HashSet<Object>(graph.nodes.OfType<CommandNode>().Select(n => n.CommandData));
        if (AssetDatabase.IsValidFolder(folder))
        {
            foreach (string guid in AssetDatabase.FindAssets("", new[] { folder }))
            {
                string assetPath = AssetDatabase.GUIDToAssetPath(guid);
                var asset = AssetDatabase.LoadMainAssetAtPath(assetPath);
                if (asset is AbstractSequenceCommandSO && !usedByGraph.Contains(asset))
                    AssetDatabase.DeleteAsset(assetPath);
            }
        }

        var exported = new Dictionary<AbstractSequenceCommandSO, AbstractSequenceCommandSO>();
        for (int i = 0; i < commands.Count; i++)
        {
            Command command = commands[i];
            AbstractSequenceCommandSO data = command.CommandData;
            if (!CommandGraphUtility.IsEmbedded(data)) continue;

            if (!exported.TryGetValue(data, out var copy))
            {
                EnsureFolder(folder);
                copy = Object.Instantiate(data);
                copy.hideFlags = HideFlags.None;
                copy.name = $"{i:00}_{data.name}";
                AssetDatabase.CreateAsset(copy, AssetDatabase.GenerateUniqueAssetPath($"{folder}/{copy.name}.asset"));
                exported.Add(data, copy);
            }
            command.CommandData = copy;
            commands[i] = command;
        }

        var sequence = AssetDatabase.LoadAssetAtPath<CutsceneSequence>(path);
        if (sequence == null)
        {
            sequence = ScriptableObject.CreateInstance<CutsceneSequence>();
            sequence.Commands = commands;
            AssetDatabase.CreateAsset(sequence, path);
        }
        else
        {
            Undo.RecordObject(sequence, "Export CutsceneGraph");
            sequence.Commands = commands;
        }

        EditorUtility.SetDirty(sequence);
        AssetDatabase.SaveAssets();
        return sequence;
    }

    public static void ExportWithPicker(CutsceneGraph graph)
    {
        if (!graph.nodes.OfType<StartNode>().Any())
        {
            EditorUtility.DisplayDialog("내보내기 실패", "Start 노드가 없습니다.", "확인");
            return;
        }

        string graphPath = AssetDatabase.GetAssetPath(graph);
        string defaultName = graph.name.EndsWith("_Graph") ? graph.name.Substring(0, graph.name.Length - 6) : graph.name + "_Sequence";
        string path = EditorUtility.SaveFilePanelInProject("CutsceneSequence로 내보내기", defaultName, "asset",
                                                          "저장할 위치를 고르세요. 기존 시퀀스를 고르면 내용을 덮어씁니다.",
                                                          Path.GetDirectoryName(graphPath).Replace('\\', '/'));
        if (string.IsNullOrEmpty(path)) return;

        if (AssetDatabase.LoadMainAssetAtPath(path) is Object existing && !(existing is CutsceneSequence))
        {
            EditorUtility.DisplayDialog("내보내기 실패", "같은 경로에 CutsceneSequence가 아닌 에셋이 있습니다.", "확인");
            return;
        }

        CutsceneSequence sequence = Export(graph, path);
        Debug.Log($"[{graph.name}] 명령 {sequence.Commands.Count}개를 '{path}'로 내보냈습니다.", sequence);
        EditorGUIUtility.PingObject(sequence);
    }

    // ── 메뉴 ─────────────────────────────────────────────────────────────

    [MenuItem("CONTEXT/CutsceneSequence/노드 그래프로 변환")]
    private static void ConvertFromInspector(MenuCommand menuCommand) => OpenNewGraph((CutsceneSequence)menuCommand.context);

    [MenuItem("CONTEXT/CutsceneGraph/CutsceneSequence 불러오기...")]
    private static void ImportFromInspector(MenuCommand menuCommand) => ImportWithPicker((CutsceneGraph)menuCommand.context);

    [MenuItem("CONTEXT/CutsceneGraph/CutsceneSequence로 내보내기...")]
    private static void ExportFromInspector(MenuCommand menuCommand) => ExportWithPicker((CutsceneGraph)menuCommand.context);

    [MenuItem("Assets/Cutscene/노드 그래프로 변환", false, 1000)]
    private static void ConvertFromProject() => OpenNewGraph((CutsceneSequence)Selection.activeObject);

    [MenuItem("Assets/Cutscene/노드 그래프로 변환", true)]
    private static bool ValidateConvertFromProject() => Selection.activeObject is CutsceneSequence;

    [MenuItem("Assets/Cutscene/CutsceneSequence로 내보내기...", false, 1001)]
    private static void ExportFromProject() => ExportWithPicker((CutsceneGraph)Selection.activeObject);

    [MenuItem("Assets/Cutscene/CutsceneSequence로 내보내기...", true)]
    private static bool ValidateExportFromProject() => Selection.activeObject is CutsceneGraph;

    // ── 내부 유틸 ─────────────────────────────────────────────────────────

    private static void OpenNewGraph(CutsceneSequence sequence)
    {
        CutsceneGraph graph = CreateGraphFrom(sequence);
        Selection.activeObject = graph;
        NodeEditorWindow.Open(graph);
    }

    private static Node FindTail(StartNode start)
    {
        Node tail = start;
        var visited = new HashSet<Node> { start };
        NodePort port = start.GetOutputPort(nameof(StartNode.next));
        while (port != null && port.Connection != null && port.Connection.node is CommandNode next && visited.Add(next))
        {
            tail = next;
            port = next.GetOutputPort(nameof(CommandNode.next));
        }
        return tail;
    }

    private static void AddToGraphAsset(Node node, NodeGraph graph)
    {
        if (!string.IsNullOrEmpty(AssetDatabase.GetAssetPath(graph))) AssetDatabase.AddObjectToAsset(node, graph);
        Undo.RegisterCreatedObjectUndo(node, "Import CutsceneSequence");
    }

    private static void EnsureFolder(string folder)
    {
        if (AssetDatabase.IsValidFolder(folder)) return;
        AssetDatabase.CreateFolder(Path.GetDirectoryName(folder).Replace('\\', '/'), Path.GetFileName(folder));
    }

    private static string ToProjectPath(string absolutePath)
    {
        absolutePath = absolutePath.Replace('\\', '/');
        string dataPath = Application.dataPath;
        return absolutePath.StartsWith(dataPath) ? "Assets" + absolutePath.Substring(dataPath.Length) : absolutePath;
    }
}
#endif
