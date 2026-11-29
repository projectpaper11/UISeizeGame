#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;
using SequenceCommand = MainSystems.ScriptSystem.Command;

[CustomPropertyDrawer(typeof(SequenceCommand))]
public sealed class CommandDrawer : PropertyDrawer
{
    private const float Padding = 7f;
    private const float Gap = 4f;
    private const float NoteHeight = 38f;
    private static float Line => EditorGUIUtility.singleLineHeight;

    private static int inlineDepth;
    private const int MaxInlineDepth = 3;

    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
    {
        float height = Padding * 2f + Line;
        var data = property.FindPropertyRelative("CommandData");
        var info = property.FindPropertyRelative("Info");
        if (data == null || info == null)
            return height + NoteHeight + Gap;

        if (!property.isExpanded) return height + Gap;

        height += Gap + Line;
        if (data.hasMultipleDifferentValues || data.objectReferenceValue == null)
            return height + Gap + NoteHeight + Gap;

        height += Gap + NoteHeight;
        if (inlineDepth >= MaxInlineDepth) return height + Gap;

        inlineDepth++;
        try
        {
            using (var asset = new SerializedObject(data.objectReferenceValue))
            {
                var field = asset.GetIterator();
                bool any = false;
                for (bool enter = true; field.NextVisible(enter); enter = false)
                {
                    if (field.propertyPath == "m_Script") continue;
                    height += Gap + EditorGUI.GetPropertyHeight(field, true);
                    any = true;
                }
                if (!any) height += Gap + Line;
            }
        }
        finally { inlineDepth--; }
        return height + Gap;
    }

    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        EditorGUI.BeginProperty(position, label, property);
        int previousIndent = EditorGUI.indentLevel;
        float previousLabelWidth = EditorGUIUtility.labelWidth;
        bool previousMixed = EditorGUI.showMixedValue;

        try
        {
            position = EditorGUI.IndentedRect(position);
            EditorGUI.indentLevel = 0;
            var data = property.FindPropertyRelative("CommandData");
            var info = property.FindPropertyRelative("Info");
            var index = info?.FindPropertyRelative("Index");
            var enabled = info?.FindPropertyRelative("Enable");

            var box = new Rect(position.x, position.y, position.width, position.height - Gap);
            GUI.Box(box, GUIContent.none, EditorStyles.helpBox);
            var row = new Rect(box.x + Padding, box.y + Padding,
                               Mathf.Max(1f, box.width - Padding * 2f), Line);

            if (data == null || index == null || enabled == null)
            {
                EditorGUI.HelpBox(box,
                    "CommandData / Info.Index / Info.Enable 필드를 확인하세요.", MessageType.Error);
                return;
            }

            Color stripe = enabled.hasMultipleDifferentValues
                ? new Color(0.9f, 0.65f, 0.25f)
                : enabled.boolValue ? new Color(0.25f, 0.7f, 0.65f) : Color.gray;
            EditorGUI.DrawRect(new Rect(box.x, box.y + 2f, 3f, box.height - 4f), stripe);

            property.isExpanded = EditorGUI.Foldout(
                Take(ref row, 14f), property.isExpanded, GUIContent.none);

            EditorGUI.PropertyField(Take(ref row, 18f), enabled,
                new GUIContent("", "이 명령의 Enable 값"));

            EditorGUI.LabelField(Take(ref row, 34f), new GUIContent("Index", "SequenceInfo.Index"));
            EditorGUI.PropertyField(Take(ref row, 40f), index, GUIContent.none);

            // PropertyField preserves the actual AbstractSequenceCommandSO type restriction.
            EditorGUI.PropertyField(row, data,
                new GUIContent("", "실행할 명령 SO를 지정하세요."));

            if (!property.isExpanded) return;

            row = new Rect(box.x + Padding, box.y + Padding + Line + Gap,
                           Mathf.Max(1f, box.width - Padding * 2f), Line);
            Object target = data.hasMultipleDifferentValues ? null : data.objectReferenceValue;
            var button = new Rect(row.xMax - 58f, row.y, 58f, Line);
            var title = new Rect(row.x, row.y, Mathf.Max(1f, row.width - 64f), Line);
            EditorGUI.LabelField(title, target != null ? target.GetType().Name : "명령 설정",
                                 EditorStyles.miniBoldLabel);
            using (new EditorGUI.DisabledScope(target == null))
            {
                if (GUI.Button(button, "SO 선택", EditorStyles.miniButton))
                {
                    Selection.activeObject = target;
                    EditorGUIUtility.PingObject(target);
                }
            }

            row.y += Line + Gap;
            row.height = NoteHeight;
            if (target == null)
            {
                EditorGUI.HelpBox(row, data.hasMultipleDifferentValues
                    ? "서로 다른 명령이 선택되어 있습니다. 하나씩 선택해 설정하세요."
                    : "위 칸에 명령 SO를 넣으면 설정이 여기에 표시됩니다.", MessageType.Info);
                return;
            }

            EditorGUI.HelpBox(row,
                "공유 SO 설정입니다. 수정하면 같은 SO를 사용하는 다른 명령에도 반영됩니다.",
                MessageType.Info);
            row.y += NoteHeight + Gap;
            if (inlineDepth >= MaxInlineDepth) return;

            EditorGUIUtility.labelWidth = Mathf.Clamp(row.width * 0.38f, 60f, 160f);
            inlineDepth++;
            try
            {
                using (var asset = new SerializedObject(target))
                {
                    asset.UpdateIfRequiredOrScript();
                    var field = asset.GetIterator();
                    bool any = false;
                    for (bool enter = true; field.NextVisible(enter); enter = false)
                    {
                        if (field.propertyPath == "m_Script") continue;
                        row.height = EditorGUI.GetPropertyHeight(field, true);
                        EditorGUI.PropertyField(row, field, true);
                        row.y += row.height + Gap;
                        any = true;
                    }
                    if (!any)
                    {
                        row.height = Line;
                        EditorGUI.LabelField(row, "편집할 직렬화 필드가 없습니다.", EditorStyles.miniLabel);
                    }
                    // SerializedObject handles Undo and marks edited assets dirty.
                    asset.ApplyModifiedProperties();
                }
            }
            finally { inlineDepth--; }
        }
        finally
        {
            EditorGUI.indentLevel = previousIndent;
            EditorGUIUtility.labelWidth = previousLabelWidth;
            EditorGUI.showMixedValue = previousMixed;
            EditorGUI.EndProperty();
        }
    }

    // The default Unity 6 Inspector uses UI Toolkit. Reuse the same drawing
    // code in a container so default and existing IMGUI inspectors agree.
    public override VisualElement CreatePropertyGUI(SerializedProperty property)
    {
        var owner = property.serializedObject;
        string path = property.propertyPath;
        return new IMGUIContainer(() =>
        {
            if (owner.targetObject == null) return;
            owner.UpdateIfRequiredOrScript();
            var current = owner.FindProperty(path);
            if (current == null) return;
            var label = new GUIContent(current.displayName);
            float height = GetPropertyHeight(current, label);
            Rect rect = GUILayoutUtility.GetRect(0f, height, GUILayout.ExpandWidth(true));
            OnGUI(rect, current, label);
            owner.ApplyModifiedProperties();
        });
    }

    private static Rect Take(ref Rect remaining, float width)
    {
        var result = new Rect(remaining.x, remaining.y, width, remaining.height);
        remaining.xMin += width + 3f;
        return result;
    }
}
#endif