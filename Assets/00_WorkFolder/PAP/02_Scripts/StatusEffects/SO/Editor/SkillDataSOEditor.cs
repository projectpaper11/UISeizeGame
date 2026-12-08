using System;
using System.Collections.Generic;
using _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects;
using UnityEditor;
using UnityEngine;
using _00_WorkFolder.PAP._02_Scripts.StatusEffects.SO;

namespace _00_WorkFolder.PAP._02_Scripts.SO.Editor
{
    [CustomEditor(typeof(SkillDataSO))]
    public class SkillDataSOEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();

            AddEffectButton("+ Add Before Solo Effect", data => data.beforeSoloEffects);
            AddEffectButton("+ Add Effect", data => data.skillEffects);
            AddEffectButton("+ Add After Solo Effect", data => data.afterSoloEffects);
        }

        // 누르면 이펙트 종류 메뉴를 띄우고, 고른 이펙트를 getList가 돌려주는 목록에 넣는다
        private void AddEffectButton(string label, Func<SkillDataSO, List<AbstractSkillEffect>> getList)
        {
            if (!GUILayout.Button(label)) return;

            GenericMenu menu = new GenericMenu();
            foreach (var type in TypeCache.GetTypesDerivedFrom<AbstractSkillEffect>())
            {
                if (type.IsAbstract) continue;
                menu.AddItem(new GUIContent(type.Name), false, () =>
                {
                    SkillDataSO data = (SkillDataSO)target;
                    Undo.RecordObject(data, "Add Effect");
                    getList(data).Add((AbstractSkillEffect)Activator.CreateInstance(type));
                    EditorUtility.SetDirty(data);
                });
            }
            menu.ShowAsContext();
        }
    }
}