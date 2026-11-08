using _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects;
using UnityEditor;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.SO.Editor
{
    [CustomEditor(typeof(PassiveDataSO))]
    public class PassiveDataSOEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();

            PassiveDataSO data = (PassiveDataSO)target;

            if (GUILayout.Button("+ Add Trigger"))
            {
                Undo.RecordObject(data, "Add Trigger");
                data.dataTrigger.Add(new PassiveDataTrigger());
                EditorUtility.SetDirty(data);
            }

            // 트리거마다 이펙트 추가 버튼을 하나씩 둔다
            for (int i = 0; i < data.dataTrigger.Count; i++)
            {
                PassiveDataTrigger trig = data.dataTrigger[i];
                if (GUILayout.Button($"+ Add Effect  ({i}: {trig.Trigger})"))
                    ShowAddEffectMenu(data, trig);
            }
        }

        private static void ShowAddEffectMenu(PassiveDataSO data, PassiveDataTrigger trig)
        {
            GenericMenu menu = new GenericMenu();
            foreach (var type in TypeCache.GetTypesDerivedFrom<AbstractSkillEffect>())
            {
                if (type.IsAbstract) continue;
                menu.AddItem(new GUIContent(type.Name), false, () =>
                {
                    Undo.RecordObject(data, "Add Effect");
                    trig.Effects.Add((AbstractSkillEffect)System.Activator.CreateInstance(type));
                    EditorUtility.SetDirty(data);
                });
            }
            menu.ShowAsContext();
        }
    }
}
