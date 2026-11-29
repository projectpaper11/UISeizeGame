#if UNITY_EDITOR
using System;
using System.Reflection;
using MainSystems.ScriptSystem.Commands;
using MainSystems.ScriptSystem.Graph;
using UnityEditor;
using UnityEngine;
using XNodeEditor;
using Object = UnityEngine.Object;

[CustomNodeEditor(typeof(CommandNode))]
public class CommandNodeEditor : NodeEditor
{
    private const int MaxTextAreaLines = 6;

    private SerializedObject _commandObject;
    private GUIStyle _wrapStyle;

    private CommandNode Node => (CommandNode)target;

    public override int GetWidth() => 320;

    public override Color GetTint() =>
        CommandGraphUtility.GetTint(Node.CommandData != null ? Node.CommandData.GetType() : null);

    public override string GetHeaderTooltip() =>
        Node.CommandData != null ? Node.CommandData.GetType().Name : "명령 SO가 비어 있습니다.";

    public override void OnBodyGUI()
    {
        serializedObject.Update();
        float previousLabelWidth = EditorGUIUtility.labelWidth;
        EditorGUIUtility.labelWidth = 96f;

        NodeEditorGUILayout.PortPair(target.GetInputPort(nameof(CommandNode.prev)),
                                     target.GetOutputPort(nameof(CommandNode.next)));

        // SequenceInfo에 필드를 추가하면 여기에도 자동으로 표시된다.
        EditorGUILayout.PropertyField(serializedObject.FindProperty(nameof(CommandNode.Info)), true);

        EditorGUI.BeginChangeCheck();
        EditorGUILayout.PropertyField(serializedObject.FindProperty(nameof(CommandNode.CommandData)),
                                      new GUIContent("Command SO"));
        if (EditorGUI.EndChangeCheck()) _commandObject = null;
        serializedObject.ApplyModifiedProperties();

        AbstractSequenceCommandSO command = Node.CommandData;
        if (command != null)
        {
            DrawOwnershipRow(command);
            DrawCommandFields(command);
        }
        else
        {
            EditorGUILayout.HelpBox("명령 SO를 넣거나, 그래프 우클릭 → 명령/ 에서 타입을 골라 만드세요.",
                                    MessageType.Info);
        }

        EditorGUIUtility.labelWidth = previousLabelWidth;
    }

    // 내장(이 노드 전용) / 공유(프로젝트 에셋) 상태와 전환 버튼
    private void DrawOwnershipRow(AbstractSequenceCommandSO command)
    {
        bool embedded = CommandGraphUtility.IsEmbedded(command);
        using (new EditorGUILayout.HorizontalScope())
        {
            GUILayout.Label(embedded ? "● 노드 전용 값" : "◆ 공유 SO (다른 곳에도 반영)", EditorStyles.miniBoldLabel);
            GUILayout.FlexibleSpace();
            if (embedded)
            {
                if (GUILayout.Button(new GUIContent("에셋으로 저장", "이 값을 별도 SO 에셋으로 빼서 다른 곳에서도 재사용합니다."),
                                     EditorStyles.miniButton))
                    ExtractToAsset(command);
            }
            else
            {
                if (GUILayout.Button(new GUIContent("노드 전용으로", "공유 SO를 복제해 이 노드만의 값으로 만듭니다."),
                                     EditorStyles.miniButton))
                    MakeLocalCopy(command);
                if (GUILayout.Button("선택", EditorStyles.miniButton, GUILayout.Width(40f)))
                    EditorGUIUtility.PingObject(command);
            }
        }
    }

    private void DrawCommandFields(AbstractSequenceCommandSO command)
    {
        if (_commandObject == null || _commandObject.targetObject != command)
            _commandObject = new SerializedObject(command);

        _commandObject.UpdateIfRequiredOrScript();
        SerializedProperty iterator = _commandObject.GetIterator();
        bool any = false;
        for (bool enter = true; iterator.NextVisible(enter); enter = false)
        {
            if (iterator.propertyPath == "m_Script") continue;
            any = true;

            TextAreaAttribute textArea = iterator.propertyType == SerializedPropertyType.String
                ? GetFieldAttribute<TextAreaAttribute>(command.GetType(), iterator.name)
                : null;
            if (textArea != null) DrawCompactTextArea(iterator, textArea);
            else EditorGUILayout.PropertyField(iterator, true);
        }
        if (!any) EditorGUILayout.LabelField("편집할 필드가 없습니다.", EditorStyles.miniLabel);
        _commandObject.ApplyModifiedProperties();
    }

    // [TextArea(20,50)] 같은 큰 텍스트도 노드 안에서는 적당한 높이로 줄여서 보여준다.
    private void DrawCompactTextArea(SerializedProperty property, TextAreaAttribute attribute)
    {
        _wrapStyle ??= new GUIStyle(EditorStyles.textArea) { wordWrap = true };
        int lines = Mathf.Clamp(attribute.minLines, 2, MaxTextAreaLines);

        EditorGUILayout.LabelField(property.displayName);
        EditorGUI.BeginChangeCheck();
        string value = EditorGUILayout.TextArea(property.stringValue, _wrapStyle,
            GUILayout.MinHeight(lines * EditorGUIUtility.singleLineHeight));
        if (EditorGUI.EndChangeCheck()) property.stringValue = value;
    }

    private void MakeLocalCopy(AbstractSequenceCommandSO shared)
    {
        Undo.RecordObject(Node, "Make Command Local");
        Node.CommandData = CommandGraphUtility.Embed(Object.Instantiate(shared), Node.graph);
        _commandObject = null;
        EditorUtility.SetDirty(Node);
        AssetDatabase.SaveAssets();
    }

    private void ExtractToAsset(AbstractSequenceCommandSO embedded)
    {
        string folder = System.IO.Path.GetDirectoryName(AssetDatabase.GetAssetPath(Node.graph));
        string path = EditorUtility.SaveFilePanelInProject("명령 SO 저장", Node.name, "asset",
                                                          "저장할 위치를 고르세요.", folder);
        if (string.IsNullOrEmpty(path)) return;

        var asset = Object.Instantiate(embedded);
        asset.hideFlags = HideFlags.None;
        AssetDatabase.CreateAsset(asset, path);
        Undo.RegisterCreatedObjectUndo(asset, "Extract Command");

        Undo.RecordObject(Node, "Extract Command");
        Node.CommandData = asset;
        EditorUtility.SetDirty(Node);

        bool stillUsed = false;
        foreach (var n in Node.graph.nodes)
            if (n is CommandNode other && other.CommandData == embedded) stillUsed = true;
        if (!stillUsed) Undo.DestroyObjectImmediate(embedded);

        _commandObject = null;
        AssetDatabase.SaveAssets();
    }

    private static T GetFieldAttribute<T>(Type type, string fieldName) where T : Attribute
    {
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        for (; type != null && type != typeof(ScriptableObject); type = type.BaseType)
        {
            FieldInfo field = type.GetField(fieldName, flags | BindingFlags.DeclaredOnly);
            if (field != null) return field.GetCustomAttribute<T>();
        }
        return null;
    }
}
#endif
