using System.Collections.Generic;
using _00_WorkFolder.KJS._00.Scripts.Dictionary;
using _00_WorkFolder.PAP._02_Scripts.SO;
using _00_WorkFolder.PAP._02_Scripts.UI.StatusEffect;
using _00_WorkFolder.PAP._02_Scripts.Unit;
using UnityEngine;
using _00_WorkFolder.PAP._02_Scripts.StatusEffects.SO;

namespace _00_WorkFolder.PAP._02_Scripts.MainSystems
{
    public class BattleSetup : MonoBehaviour
    {
        private const float FormationSpacing = 7f;
        private const float SummonHorizontalMargin = 2f;
        private const int FinalBossPhaseCostBonus = 3;

        [SerializeField] private CurrentGameDataSO gameData;
        [SerializeField] private Transform playerSpawnPoint;
        [SerializeField] private Transform enemySpawnPoint;
        [SerializeField] private Transform statusViewParent;
        [SerializeField] private StatusFrameView statusViewPrefab;
        [SerializeField] private StatusFrameView bossStatusViewPrefab;
        [SerializeField] private UnitView viewPrefab;
        [SerializeField] private UnitView bossViewPrefab;
        [SerializeField] private AudioSource bgmSource;
        [SerializeField] private AudioClip[] normalBattleThemes;
        
        public static BattleSetup Instance { get; private set; }
        public CurrentGameDataSO GameData => gameData;
        private bool _finalBossSecondPhaseCostGranted;
        private bool HasFinalBossCostBonus => gameData.IsFinalStage && gameData.AscensionLevel >= 7;
        
        private void Start()
        {
            SetUp();
            Instance = this;
        }

        private void SetUp()
        {
            SetupUnits();
            SetupBgm();
            if (HasFinalBossCostBonus)
                PublicCostManager.Instance.ChangeTeamCost(Team.Enemy, FinalBossPhaseCostBonus);
        }

        private void SetupBgm()
        {
            AudioClip targetClip = null;
            if (gameData.TargetUnitList[0].bgmClip != null)
                targetClip = gameData.TargetUnitList[0].bgmClip;
            else
                targetClip  = normalBattleThemes[Random.Range(0, normalBattleThemes.Length)];
            bgmSource.clip = targetClip;
            bgmSource.loop = true;
            bgmSource.Play();
        }

        private void SetupUnits()
        {
            var dictionaryManager = DictionaryManager.Instance;
            foreach (UnitDataSO data in gameData.TargetUnitList)
            {
                CreateUnit(data,Team.Enemy);

                if (dictionaryManager != null && dictionaryManager.monsterDictionaryData.TryDiscover(data.unitName))
                    dictionaryManager.Save(dictionaryManager.monsterDictionaryData);
            }
            
            foreach (UnitDataSO data in gameData.PlayerUnitList)
            {
                CreateUnit(data, Team.Player);
            }
        }
        
        public Unit.Unit CreateUnit(UnitDataSO data, Team team)
        {
            Transform spawn = GetSpawnPoint(team);
            return CreateUnit(data, team, spawn ? FindFreeSlot(spawn.position) : viewPrefab.transform.position,
                spawn ? spawn.rotation : viewPrefab.transform.rotation);
        }

        private static Vector3 FindFreeSlot(Vector3 origin)
        {
            var positions = SequenceManager.Instance.UnitPositions;
            for (int slot = 0; slot < positions.Count; slot++)
            {
                Vector3 candidate = origin + Vector3.right * FormationOffset(slot);
                if (!IsOccupied(positions, candidate))
                    return candidate;
            }

            return origin + Vector3.right * FormationOffset(positions.Count);
        }

        public bool CanSummon(UnitDataSO data, Team team) => TryGetSummonPlacement(data, team, out _, out _);

        public bool TrySummon(UnitDataSO data, Team team, out Unit.Unit unit)
        {
            unit = null;
            if (!TryGetSummonPlacement(data, team, out var spawn, out var position))
                return false;

            unit = CreateUnit(data, team, position, spawn.rotation);
            return true;
        }

        private bool TryGetSummonPlacement(UnitDataSO data, Team team, out Transform spawn, out Vector3 position)
        {
            spawn = GetSpawnPoint(team);
            position = default;
            var sequence = SequenceManager.Instance;
            if (!data || data.isMain || !data.profile || !spawn || !sequence)
                return false;

            var positions = sequence.UnitPositions;
            var camera = Camera.main;
            for (int slot = 0; slot <= positions.Count; slot++)
            {
                Vector3 candidate = spawn.position + Vector3.right * FormationOffset(slot);
                if (!IsOnScreen(camera, candidate) || IsOccupied(positions, candidate))
                    continue;

                position = candidate;
                return true;
            }

            return false;
        }

        private Transform GetSpawnPoint(Team team) => team switch
        {
            Team.Player => playerSpawnPoint,
            Team.Enemy => enemySpawnPoint,
            _ => null
        };

        private static float FormationOffset(int slot)
        {
            int distance = (slot + 1) / 2;
            return distance * FormationSpacing * (slot % 2 == 0 ? 1 : -1);
        }

        private static bool IsOnScreen(Camera camera, Vector3 position)
        {
            if (!camera)
                return true;

            Vector3 viewport = camera.WorldToViewportPoint(position);
            Vector3 left = camera.WorldToViewportPoint(position - Vector3.right * SummonHorizontalMargin);
            Vector3 right = camera.WorldToViewportPoint(position + Vector3.right * SummonHorizontalMargin);
            return viewport.z > 0f && viewport.y >= 0f && viewport.y <= 1f
                && left.x >= 0f && right.x <= 1f;
        }

        private static bool IsOccupied(Dictionary<Unit.Unit, Vector3> positions, Vector3 candidate)
        {
            const float clearance = FormationSpacing * 0.48f;
            foreach (Vector3 position in positions.Values)
            {
                if (((Vector2)(position - candidate)).sqrMagnitude < clearance * clearance)
                    return true;
            }

            return false;
        }

        private Unit.Unit CreateUnit(UnitDataSO data, Team team, Vector3 position, Quaternion rotation)
        {
            var bonuses = team == Team.Player ? gameData.GetSeizedStats(data) : default;
            var unit = new Unit.Unit(data, team, bonuses.health, bonuses.damage);
            BalanceDataSO balance = gameData.Balance;
            if (team == Team.Enemy && balance)
            {
                bool bossStage = gameData.IsBossStage;
                float healthRate = balance.HealthRate(gameData.CurrentLevel, gameData.CurrentStage, bossStage);
                float damageRate = balance.DamageRate(gameData.CurrentLevel, gameData.CurrentStage, bossStage);
                int ascension = gameData.AscensionLevel;

                if (!bossStage)
                {
                    if (ascension >= 1) healthRate *= 1.2f;
                    if (ascension >= 2) damageRate *= 1.2f;
                }
                else if (balance.IsAscensionBoss(data))
                {
                    if (ascension >= 3 && !gameData.IsFinalStage) healthRate *= 1.25f;
                    if (ascension >= 4) damageRate *= 1.2f;
                }

                unit.ScaleStats(healthRate, damageRate);
            }
            var view = Instantiate(viewPrefab, position, rotation);
            StatusFrameView statusView = null;
            TurnManager.Instance.RegisterUnit(unit);

            try
            {
                statusView = Instantiate(statusViewPrefab, statusViewParent);
                view.Initialize(unit, statusView);
                return unit;
            }
            catch
            {
                TurnManager.Instance.RemoveUnit(unit);
                SequenceManager.Instance.UnregisterUnit(unit);
                if (statusView && view.StatusFrameView != statusView)
                    Destroy(statusView.gameObject);
                view.Cleanup();
                throw;
            }
        }
        
        public Unit.Unit CreateBoss(UnitDataSO data, Team team)
        {
            Unit.Unit unit = new Unit.Unit(data, team);
            if (team == Team.Enemy && gameData.AscensionLevel >= 4)
                unit.ScaleStats(1f, 1.2f);

            UnitView view = Instantiate(bossViewPrefab, new Vector3(0,1,0), Quaternion.identity);
            TurnManager.Instance.RegisterUnit(unit);
            StatusFrameView statusView = Instantiate(bossStatusViewPrefab, statusViewParent);
            view.Initialize(unit, statusView);

            if (team == Team.Enemy && HasFinalBossCostBonus && !_finalBossSecondPhaseCostGranted)
            {
                _finalBossSecondPhaseCostGranted = true;
                PublicCostManager.Instance.ChangeTeamCost(Team.Enemy, FinalBossPhaseCostBonus);
            }

            return unit;
        }
    }
}
