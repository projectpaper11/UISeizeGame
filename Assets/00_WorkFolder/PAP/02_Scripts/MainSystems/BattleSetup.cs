using System.Collections.Generic;
using _00_WorkFolder.KJS._00.Scripts.Dictionary;
using _00_WorkFolder.PAP._02_Scripts.SeizeSystem;
using _00_WorkFolder.PAP._02_Scripts.SO;
using _00_WorkFolder.PAP._02_Scripts.UI;
using _00_WorkFolder.PAP._02_Scripts.UI.StatusEffect;
using _00_WorkFolder.PAP._02_Scripts.Unit;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using _00_WorkFolder.PAP._02_Scripts.StatusEffects.SO;

namespace _00_WorkFolder.PAP._02_Scripts.MainSystems
{
    public class BattleSetup : MonoBehaviour
    {
        private const float FormationSpacing = 4.5f;
        private const float SummonHorizontalMargin = 2f;
        private const int MaxFieldUnitsForSummon = 3;          // 한 팀 필드에 살아 있는 유닛이 이만큼이면 소환 불가
        private const int FinalBossPhaseCostBonus = 4;
        private const float BgmSwapFadeDuration = 0.6f;
        private const float BgmEndFadeDuration = 1.5f;
        private const float PlayerSummonHealthShare = 0.1f;   // 주인공이 기본보다 늘린 최대 체력 중 소환물이 받는 비율
        private const float PlayerSummonDamageShare = 0.5f;   // 주인공이 기본보다 늘린 공격력 중 소환물이 받는 비율
        private const float AscNormalHealthRate = 1.3f;       // 승천1: 일반 적 최대 체력
        private const float AscBossHealthRate = 1.1f;         // 승천1: 보스 최대 체력
        private const float AscAllDamageRate = 1.25f;         // 승천2: 모든 적 공격력
        private const float AscBossExtraHealthRate = 1.15f;   // 승천3: 보스 최대 체력 추가
        private const float AscBossDamageRate = 1.2f;         // 승천4: 보스 공격력
        private const int AscManaCapLevel = 5;                // 승천5: 플레이어 최대 마나 상한
        private const int AscPlayerManaCap = 5;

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
            Unit.Unit.PlayerCostLimit = gameData.AscensionLevel >= AscManaCapLevel ? AscPlayerManaCap : Unit.Unit.MaxCostLimit;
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

            unit = CreateUnit(data, team, position, spawn.rotation, true);
            return true;
        }

        private bool TryGetSummonPlacement(UnitDataSO data, Team team, out Transform spawn, out Vector3 position)
        {
            spawn = GetSpawnPoint(team);
            position = default;
            var sequence = SequenceManager.Instance;
            if (!data || data.isMain || !data.profile || !spawn || !sequence)
                return false;
            if (LivingUnitCount(team) >= MaxFieldUnitsForSummon)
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

        private static int LivingUnitCount(Team team)
        {
            int count = 0;
            if (!TurnManager.Instance) return count;
            foreach (Unit.Unit unit in TurnManager.Instance.GetUnits(team, true))
                if (unit.Health > 0 && !unit.IsDead) count++;
            return count;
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

        private Unit.Unit CreateUnit(UnitDataSO data, Team team, Vector3 position, Quaternion rotation, bool isSummon = false)
        {
            var bonuses = team == Team.Player ? gameData.GetSeizedStats(data) : default;
            int healthBonus = bonuses.health, damageBonus = bonuses.damage;
            Unit.Unit main = SeizeMainManager.Instance ? SeizeMainManager.Instance.mainUnit : null;
            if (isSummon && team == Team.Player && main != null)
            {
                healthBonus += Mathf.RoundToInt(Mathf.Max(0, main.MaxHealth - main.Data.health) * PlayerSummonHealthShare);
                damageBonus += Mathf.RoundToInt(Mathf.Max(0, main.Damage - main.Data.damage) * PlayerSummonDamageShare);
            }
            var unit = new Unit.Unit(data, team, healthBonus, damageBonus);
            BalanceDataSO balance = gameData.Balance;
            if (team == Team.Enemy && balance)
            {
                bool bossStage = gameData.IsBossStage;
                float healthRate = balance.HealthRate(gameData.CurrentLevel, gameData.CurrentStage, bossStage);
                float damageRate = balance.DamageRate(gameData.CurrentLevel, gameData.CurrentStage, bossStage);
                ApplyAscension(bossStage, ref healthRate, ref damageRate);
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
        
        private void ApplyAscension(bool bossStage, ref float healthRate, ref float damageRate) =>
            ApplyAscension(gameData.AscensionLevel, bossStage, ref healthRate, ref damageRate);

        // 유닛 에디터의 예상 수치도 같은 계산을 쓴다
        public static void ApplyAscension(int ascension, bool bossStage, ref float healthRate, ref float damageRate)
        {
            if (ascension >= 1) healthRate *= bossStage ? AscBossHealthRate : AscNormalHealthRate;
            if (ascension >= 2) damageRate *= AscAllDamageRate;
            if (!bossStage) return;
            if (ascension >= 3) healthRate *= AscBossExtraHealthRate;
            if (ascension >= 4) damageRate *= AscBossDamageRate;
        }

        public Unit.Unit CreateBoss(UnitDataSO data, Team team)
        {
            Unit.Unit unit = new Unit.Unit(data, team);
            BalanceDataSO balance = gameData.Balance;
            if (team == Team.Enemy && balance)
            {
                float healthRate = balance.HealthRate(gameData.CurrentLevel, gameData.CurrentStage, true);
                float damageRate = balance.DamageRate(gameData.CurrentLevel, gameData.CurrentStage, true);
                ApplyAscension(true, ref healthRate, ref damageRate);
                unit.ScaleStats(healthRate, damageRate);
            }

            UnitView view = Instantiate(bossViewPrefab, new Vector3(0,1,0), Quaternion.identity);
            TurnManager.Instance.RegisterUnit(unit);
            StatusFrameView statusView = Instantiate(bossStatusViewPrefab, statusViewParent);
            view.Initialize(unit, statusView);
            // 전투 도중 나타나는 보스도 [전투 시작 시] 패시브를 받는다
            if (TurnManager.Instance.CurrentTurn > 0)
            {
                unit.TriggerPassives(Passive.PassiveTrigger.OnBattleStarted, new Passive.PassiveContext());
                view.StatusFrameView.Refresh(unit.StatusInstances);
            }
            if (team == Team.Enemy)
                SwapBgm(data.bgmClip);

            if (team == Team.Enemy && HasFinalBossCostBonus && !_finalBossSecondPhaseCostGranted)
            {
                _finalBossSecondPhaseCostGranted = true;
                PublicCostManager.Instance.ChangeTeamCost(Team.Enemy, FinalBossPhaseCostBonus);
            }

            return unit;
        }

        // 승리·패배 창이 뜰 때 전투 BGM을 서서히 끈다
        public void FadeOutBgm()
        {
            if (!bgmSource) return;
            bgmSource.DOKill();
            bgmSource.DOFade(0f, BgmEndFadeDuration).SetEase(Ease.OutQuad)
                .OnComplete(() => bgmSource.Stop())
                .ToUniTask().Forget();
        }

        private void SwapBgm(AudioClip clip)
        {
            if (!clip || !bgmSource || bgmSource.clip == clip) return;
            float volume = bgmSource.volume;
            bgmSource.DOKill();
            bgmSource.DOFade(0f, BgmSwapFadeDuration).OnComplete(() =>
            {
                bgmSource.clip = clip;
                bgmSource.loop = true;
                bgmSource.Play();
                bgmSource.DOFade(volume, BgmSwapFadeDuration);
            });
        }
    }
}
