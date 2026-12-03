using System.Collections.Generic;
using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.StatusEffects.SO;
using UnityEditor;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.SO.Editor
{
    // 체력/공격력 옆에 이 유닛이 나오는 스테이지의 예상 수치를 보여준다 (BattleSetup.CreateUnit과 같은 계산)
    [CustomEditor(typeof(UnitDataSO))]
    public class UnitDataSOEditor : UnityEditor.Editor
    {
        private const string AscensionPrefKey = "UnitDataSOEditor.Ascension";
        private const string FoldPrefKey = "UnitDataSOEditor.StageFold";
        private const float PreviewWidth = 170f;

        private LevelUnitListData _levelList;
        private BalanceDataSO _balance;
        private readonly List<(int stage, int level, bool boss, int health, int damage)> _rows = new();

        private void OnEnable()
        {
            _levelList = FindFirst<LevelUnitListData>();
            CurrentGameDataSO gameData = FindFirst<CurrentGameDataSO>();
            _balance = gameData && gameData.Balance ? gameData.Balance : FindFirst<BalanceDataSO>();
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            int ascension = EditorPrefs.GetInt(AscensionPrefKey, 0);
            BuildRows(ascension);

            SerializedProperty prop = serializedObject.GetIterator();
            bool enterChildren = true;
            while (prop.NextVisible(enterChildren))
            {
                enterChildren = false;
                using (new EditorGUI.DisabledScope(prop.propertyPath == "m_Script"))
                {
                    if (prop.name == nameof(UnitDataSO.health))
                        DrawWithPreview(prop, true);
                    else if (prop.name == nameof(UnitDataSO.damage))
                    {
                        DrawWithPreview(prop, false);
                        DrawStageTable(ascension);
                    }
                    else
                        EditorGUILayout.PropertyField(prop, true);
                }
            }

            serializedObject.ApplyModifiedProperties();
        }

        private void BuildRows(int ascension)
        {
            _rows.Clear();
            if (!_levelList || !_balance) return;

            var data = (UnitDataSO)target;
            int health = serializedObject.FindProperty(nameof(UnitDataSO.health)).intValue;
            int damage = serializedObject.FindProperty(nameof(UnitDataSO.damage)).intValue;
            for (int stage = 0; stage < CurrentGameDataSO.StageCount; stage++)
            {
                var (level, boss) = CurrentGameDataSO.GetStageInfo(stage);
                if (!Contains(PoolFor(level, boss), data)) continue;

                float healthRate = _balance.HealthRate(level, stage, boss);
                float damageRate = _balance.DamageRate(level, stage, boss);
                BattleSetup.ApplyAscension(ascension, boss, ref healthRate, ref damageRate);
                _rows.Add((stage, level, boss,
                    Mathf.Max(1, Mathf.RoundToInt(health * healthRate)),
                    Mathf.RoundToInt(damage * damageRate)));
            }
        }

        // SelectionManager가 스테이지마다 적을 뽑는 목록과 같다
        private List<LevelUnitDataSO> PoolFor(int level, bool boss)
        {
            if (boss)
                return level switch
                {
                    2 => _levelList.level2Boss,
                    3 => _levelList.level3Boss,
                    _ => _levelList.level4Units,
                };
            return level switch
            {
                1 => _levelList.level1Units,
                2 => _levelList.level2Units,
                3 => _levelList.level3Units,
                _ => _levelList.level4Units,
            };
        }

        private static bool Contains(List<LevelUnitDataSO> pool, UnitDataSO data)
        {
            if (pool == null) return false;
            foreach (LevelUnitDataSO group in pool)
                if (group && group.units != null && group.units.Contains(data))
                    return true;
            return false;
        }

        private void DrawWithPreview(SerializedProperty prop, bool isHealth)
        {
            Rect rect = EditorGUILayout.GetControlRect();
            Rect field = new Rect(rect.x, rect.y, rect.width - PreviewWidth - 6f, rect.height);
            Rect preview = new Rect(rect.xMax - PreviewWidth, rect.y, PreviewWidth, rect.height);
            EditorGUI.PropertyField(field, prop);
            EditorGUI.LabelField(preview, PreviewText(isHealth), EditorStyles.miniBoldLabel);
        }

        private string PreviewText(bool isHealth)
        {
            if (!_levelList || !_balance) return "밸런스/레벨 데이터 없음";
            if (_rows.Count == 0) return "스테이지 목록에 없음";
            int min = int.MaxValue, max = int.MinValue;
            foreach (var row in _rows)
            {
                int value = isHealth ? row.health : row.damage;
                min = Mathf.Min(min, value);
                max = Mathf.Max(max, value);
            }
            return min == max ? $"예상 {min}" : $"예상 {min} ~ {max}";
        }

        private void DrawStageTable(int ascension)
        {
            bool fold = EditorPrefs.GetBool(FoldPrefKey, true);
            bool newFold = EditorGUILayout.Foldout(fold, "스테이지별 예상 체력 / 공격력", true);
            if (newFold != fold) EditorPrefs.SetBool(FoldPrefKey, newFold);
            if (!newFold) return;

            using (new EditorGUI.IndentLevelScope())
            {
                int newAscension = EditorGUILayout.IntSlider("승천 단계", ascension, 0, CurrentGameDataSO.MaxAscensionLevel);
                if (newAscension != ascension) EditorPrefs.SetInt(AscensionPrefKey, newAscension);

                if (_rows.Count == 0)
                {
                    EditorGUILayout.LabelField("적 스테이지 목록(Level Unit list)에 들어 있지 않습니다.", EditorStyles.miniLabel);
                    return;
                }

                foreach (var row in _rows)
                {
                    string stageName = $"스테이지 {row.stage + 1} (레벨 {row.level}{(row.boss ? ", 보스" : "")})";
                    EditorGUILayout.LabelField(stageName, $"체력 {row.health}   공격력 {row.damage}");
                }
            }
        }

        private static T FindFirst<T>() where T : Object
        {
            string[] guids = AssetDatabase.FindAssets("t:" + typeof(T).Name);
            return guids.Length > 0 ? AssetDatabase.LoadAssetAtPath<T>(AssetDatabase.GUIDToAssetPath(guids[0])) : null;
        }
    }
}
