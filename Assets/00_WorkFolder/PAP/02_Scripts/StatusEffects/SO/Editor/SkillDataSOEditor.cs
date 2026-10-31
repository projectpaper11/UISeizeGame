using _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects;
using UnityEditor;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.SO.Editor
{
    [CustomEditor(typeof(SkillDataSO))]
    public class SkillDataSOEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();

            if (GUILayout.Button("+ Add Effect"))
            {
                GenericMenu menu = new GenericMenu();
                foreach (var type in TypeCache.GetTypesDerivedFrom<AbstractSkillEffect>())
                {
                    if (type.IsAbstract) continue;
                    menu.AddItem(new GUIContent(type.Name), false, () =>
                    {
                        SkillDataSO data = (SkillDataSO)target;
                        Undo.RecordObject(data, "Add Effect");
                        data.skillEffects.Add((AbstractSkillEffect)System.Activator.CreateInstance(type));
                        EditorUtility.SetDirty(data);
                    });
                }
                menu.ShowAsContext();
            }
        }
    }
}