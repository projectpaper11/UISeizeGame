using _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects;
using UnityEditor;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.SO.Editor
{
    // SerializeReference 리스트에서 "Element 0" 대신 실제 클래스 이름을 보여준다
    [CustomPropertyDrawer(typeof(AbstractSkillEffect), true)]
    public class AbstractSkillEffectDrawer : PropertyDrawer
    {
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            GUIContent typeLabel = new GUIContent(GetTypeName(property));
            EditorGUI.BeginProperty(position, typeLabel, property);

            Rect line = new Rect(position.x, position.y, position.width, EditorGUIUtility.singleLineHeight);
            property.isExpanded = EditorGUI.Foldout(line, property.isExpanded, typeLabel, true);

            if (property.isExpanded)
            {
                EditorGUI.indentLevel++;
                float y = line.yMax + EditorGUIUtility.standardVerticalSpacing;

                SerializedProperty child = property.Copy();
                SerializedProperty end = property.GetEndProperty();
                if (child.NextVisible(true))
                {
                    while (!SerializedProperty.EqualContents(child, end))
                    {
                        float height = EditorGUI.GetPropertyHeight(child, true);
                        EditorGUI.PropertyField(new Rect(position.x, y, position.width, height), child, true);
                        y += height + EditorGUIUtility.standardVerticalSpacing;

                        if (!child.NextVisible(false)) break;
                    }
                }

                EditorGUI.indentLevel--;
            }

            EditorGUI.EndProperty();
        }

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            float height = EditorGUIUtility.singleLineHeight;
            if (!property.isExpanded) return height;

            SerializedProperty child = property.Copy();
            SerializedProperty end = property.GetEndProperty();
            if (child.NextVisible(true))
            {
                while (!SerializedProperty.EqualContents(child, end))
                {
                    height += EditorGUI.GetPropertyHeight(child, true) + EditorGUIUtility.standardVerticalSpacing;

                    if (!child.NextVisible(false)) break;
                }
            }

            return height;
        }

        private static string GetTypeName(SerializedProperty property)
        {
            object value = property.managedReferenceValue;
            return value != null ? value.GetType().Name : "(None)";
        }
    }
}
