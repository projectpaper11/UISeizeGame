using System;
using System.Collections.Generic;
using _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects;
using _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.DamageModifiers;
using UnityEditor;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.SO.Editor
{
    // DamageEffect의 타격(HitData) 하나를 그린다.
    // 기본 값(percent, delay, vfx …)은 그대로 그리고, 피해 수정자 두 목록은
    // "추가"로 종류를 골라 넣고, ×로 지우고, 펼쳐서 값을 고칠 수 있게 한다
    [CustomPropertyDrawer(typeof(HitData))]
    public class HitDataDrawer : PropertyDrawer
    {
        private static float Line => EditorGUIUtility.singleLineHeight;
        private static float Gap => EditorGUIUtility.standardVerticalSpacing;
        private const float RemoveWidth = 22f;

        private static readonly (string field, string title)[] ModifierLists =
        {
            ("modifiers", "Damage Modifiers"),
            ("lastModifiers", "Last Modifiers"),
        };

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            SplitSharedModifiers(property.serializedObject);

            EditorGUI.BeginProperty(position, label, property);

            Rect line = new Rect(position.x, position.y, position.width, Line);
            property.isExpanded = EditorGUI.Foldout(line, property.isExpanded, HitTitle(property, label), true);

            if (property.isExpanded)
            {
                EditorGUI.indentLevel++;
                float y = line.yMax + Gap;

                // 수정자 목록을 뺀 나머지 값들
                foreach (SerializedProperty child in VisibleChildren(property))
                {
                    if (IsModifierList(child.name)) continue;
                    float h = EditorGUI.GetPropertyHeight(child, true);
                    EditorGUI.PropertyField(new Rect(position.x, y, position.width, h), child, true);
                    y += h + Gap;
                }

                foreach ((string field, string title) in ModifierLists)
                {
                    SerializedProperty list = property.FindPropertyRelative(field);
                    if (list != null) y = DrawModifierList(position, y, list, title);
                }

                EditorGUI.indentLevel--;
            }

            EditorGUI.EndProperty();
        }

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            float height = Line;
            if (!property.isExpanded) return height;

            foreach (SerializedProperty child in VisibleChildren(property))
            {
                if (IsModifierList(child.name)) continue;
                height += EditorGUI.GetPropertyHeight(child, true) + Gap;
            }

            foreach ((string field, string _) in ModifierLists)
            {
                SerializedProperty list = property.FindPropertyRelative(field);
                if (list == null) continue;
                height += Line + Gap;   // 목록 제목
                for (int i = 0; i < list.arraySize; i++)
                    height += ModifierHeight(list.GetArrayElementAtIndex(i)) + Gap;
                height += Line + Gap;   // 추가 버튼
            }

            return height;
        }

        // ───────── 수정자 목록 ─────────

        private static float DrawModifierList(Rect position, float y, SerializedProperty list, string title)
        {
            EditorGUI.LabelField(new Rect(position.x, y, position.width, Line), title, EditorStyles.boldLabel);
            y += Line + Gap;

            EditorGUI.indentLevel++;
            for (int i = 0; i < list.arraySize; i++)
            {
                SerializedProperty element = list.GetArrayElementAtIndex(i);
                float h = ModifierHeight(element);
                DrawModifier(new Rect(position.x, y, position.width, h), element, list, i);
                y += h + Gap;
            }

            Rect button = EditorGUI.IndentedRect(new Rect(position.x, y, position.width, Line));
            if (GUI.Button(button, "추가"))
                ShowAddMenu(list);
            y += Line + Gap;
            EditorGUI.indentLevel--;

            return y;
        }

        private static void DrawModifier(Rect rect, SerializedProperty element, SerializedProperty list, int index)
        {
            Rect header = new Rect(rect.x, rect.y, rect.width - RemoveWidth - 4f, Line);
            Rect remove = new Rect(rect.xMax - RemoveWidth, rect.y, RemoveWidth, Line);

            element.isExpanded = EditorGUI.Foldout(header, element.isExpanded, TypeName(element), true);

            if (GUI.Button(remove, "×"))
            {
                element.managedReferenceValue = null;
                list.DeleteArrayElementAtIndex(index);
                list.serializedObject.ApplyModifiedProperties();
                GUIUtility.ExitGUI();   // 지운 뒤 같은 프레임에 나머지를 그리지 않게
            }

            if (!element.isExpanded) return;

            EditorGUI.indentLevel++;
            float y = header.yMax + Gap;
            foreach (SerializedProperty child in VisibleChildren(element))
            {
                float h = EditorGUI.GetPropertyHeight(child, true);
                EditorGUI.PropertyField(new Rect(rect.x, y, rect.width, h), child, true);
                y += h + Gap;
            }
            EditorGUI.indentLevel--;
        }

        private static float ModifierHeight(SerializedProperty element)
        {
            float height = Line;
            if (!element.isExpanded) return height;
            foreach (SerializedProperty child in VisibleChildren(element))
                height += EditorGUI.GetPropertyHeight(child, true) + Gap;
            return height;
        }

        // AbstractDamageModifier를 상속한 클래스를 전부 찾아 메뉴로 보여 준다 (새 수정자를 만들면 자동으로 추가됨)
        private static void ShowAddMenu(SerializedProperty list)
        {
            SerializedObject so = list.serializedObject;
            string path = list.propertyPath;

            GenericMenu menu = new GenericMenu();
            foreach (Type type in TypeCache.GetTypesDerivedFrom<AbstractDamageModifier>())
            {
                if (type.IsAbstract || type.IsGenericType) continue;
                menu.AddItem(new GUIContent(ObjectNames.NicifyVariableName(type.Name)), false, () =>
                {
                    so.Update();
                    SerializedProperty target = so.FindProperty(path);
                    int i = target.arraySize;
                    target.arraySize++;
                    SerializedProperty element = target.GetArrayElementAtIndex(i);
                    element.managedReferenceValue = Activator.CreateInstance(type);
                    element.isExpanded = true;
                    so.ApplyModifiedProperties();
                });
            }

            if (menu.GetItemCount() == 0)
                menu.AddDisabledItem(new GUIContent("No classes derive from AbstractDamageModifier"));
            menu.ShowAsContext();
        }

        // 타격을 + 로 복제하면 수정자가 "같은 객체"를 가리켜서, 하나를 고치면 다른 타격 것도 같이 바뀐다.
        // 같은 수정자를 두 군데서 가리키면 뒤쪽을 복사본으로 바꿔 따로 쓰게 한다
        private static void SplitSharedModifiers(SerializedObject so)
        {
            List<(string path, long id)> found = new List<(string, long)>();
            SerializedProperty it = so.GetIterator();
            while (it.Next(true))
            {
                if (it.propertyType != SerializedPropertyType.ManagedReference) continue;
                if (it.managedReferenceValue is AbstractDamageModifier)
                    found.Add((it.propertyPath, it.managedReferenceId));
            }

            HashSet<long> seen = new HashSet<long>();
            foreach ((string path, long id) in found)
            {
                if (seen.Add(id)) continue;
                SerializedProperty shared = so.FindProperty(path);
                object value = shared.managedReferenceValue;
                shared.managedReferenceValue = JsonUtility.FromJson(JsonUtility.ToJson(value), value.GetType());
            }
        }

        // ───────── 공통 ─────────

        private static GUIContent HitTitle(SerializedProperty property, GUIContent label)
        {
            SerializedProperty percent = property.FindPropertyRelative("percent");
            string name = label.text.StartsWith("Element ") && int.TryParse(label.text.Substring(8), out int index)
                ? "Hit " + (index + 1)
                : label.text;
            int count = property.FindPropertyRelative("modifiers").arraySize + property.FindPropertyRelative("lastModifiers").arraySize;
            string suffix = count > 0 ? $"  ·  {count} modifier" + (count > 1 ? "s" : "") : "";
            return new GUIContent(percent != null ? $"{name}  ·  {percent.intValue}%{suffix}" : name + suffix);
        }

        private static bool IsModifierList(string name) => name == "modifiers" || name == "lastModifiers";

        private static GUIContent TypeName(SerializedProperty element)
        {
            object value = element.managedReferenceValue;
            return new GUIContent(value != null ? ObjectNames.NicifyVariableName(value.GetType().Name) : "Missing Class");
        }

        private static IEnumerable<SerializedProperty> VisibleChildren(SerializedProperty property)
        {
            SerializedProperty child = property.Copy();
            SerializedProperty end = property.GetEndProperty();
            if (!child.NextVisible(true)) yield break;
            while (!SerializedProperty.EqualContents(child, end))
            {
                yield return child.Copy();
                if (!child.NextVisible(false)) yield break;
            }
        }
    }
}
