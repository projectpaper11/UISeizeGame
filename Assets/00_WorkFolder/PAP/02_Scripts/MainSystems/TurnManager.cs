using System.Collections.Generic;
using System.Linq;
using _00_WorkFolder.KJS._00.Scripts.SeungChun;
using _00_WorkFolder.PAP._02_Scripts.Commands;
using _00_WorkFolder.PAP._02_Scripts.Passive;
using _00_WorkFolder.PAP._02_Scripts.SeizeSystem;
using _00_WorkFolder.PAP._02_Scripts.Skill;
using _00_WorkFolder.PAP._02_Scripts.Skill.Select;
using _00_WorkFolder.PAP._02_Scripts.StatusEffects;
using _00_WorkFolder.PAP._02_Scripts.StatusEffects.Handlers;
using _00_WorkFolder.PAP._02_Scripts.StatusEffects.SO;
using _00_WorkFolder.PAP._02_Scripts.UI;
using _00_WorkFolder.PAP._02_Scripts.Unit;
using Cysharp.Threading.Tasks;
using Febucci.UI;
using MoreMountains.Feedbacks;
using Seize.Audio;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.MainSystems
{
    public class TurnManager : MonoBehaviour
    {
        public static TurnManager Instance { get; private set; }

        [SerializeField] private TypewriterByCharacter turnWriter;
        [SerializeField] private TurnPassUI turnPass;
        [SerializeField] private WinSystem winSystem;
        [SerializeField] private DefeatSystem defeatSystem;
        [SerializeField] private MMF_Player deadPlayer;
        [SerializeField] private CurrentGameDataSO gameData;
        public Team CurrentTeam { get; private set; } = Team.Ready;
        
        public bool IsBusy { get; private set; }
        internal bool BattleEnded => _battleEnded;
        
        public int CurrentTurn { get; private set; }
        
        private List<Unit.Unit> _units = new List<Unit.Unit>();
        private List<Unit.Unit> _deadUnits = new List<Unit.Unit>();
        private bool _battleEnded;

        private void Awake() => Instance = this;

        public async UniTaskVoid BeginTurn(Team team)
        {
            IsBusy = true;
            // 막간 대사가 나오는 동안에는 다음 턴을 시작하지 않는다
            await UniTask.WaitUntil(() => !StoryInterlude.IsPlaying);
            CurrentTeam = team;
            SelectController.Instance.CloseAll();
            if (team == Team.Player)
            {
                CurrentTurn++;

                if (CurrentTurn == 1)
                {
                    foreach (Unit.Unit unit in _units.ToList())
                    {
                        PassiveContext ctx = new PassiveContext();
                        unit.TriggerPassives(PassiveTrigger.OnBattleStarted, ctx);
                
                        SequenceManager.Instance.UnitViews[unit].StatusFrameView.Refresh(unit.StatusInstances);
                    }
                }
                
                turnWriter.ShowText(CurrentTurn.ToString());
                SeizeAudio.Instance?.PlayAllyTurnStart();
                SelectController.Instance.ReturnAll();
            }
            else if (team == Team.Enemy)
            {
                SeizeAudio.Instance?.PlayEnemyTurnStart();
            }
            turnPass.PassTurnCount(CurrentTurn, team);
            PublicCostManager.Instance.ChangeTeamCost(CurrentTeam, CurrentTurn);
            
            foreach (Unit.Unit unit in _units.Where(x => x.CurrentTeam == team).ToList())
            {
                if (SequenceManager.Instance.UnitViews[unit] == null) continue;
                PassiveContext ctx = new PassiveContext();
                unit.TriggerPassives(PassiveTrigger.OnTurnStarted, ctx);

                foreach (StatusInstance instance in unit.StatusInstances)
                {
                    StatusContext statusContext = new StatusContext
                    {
                        Owner = unit,
                        Instance = instance
                    };
                    instance.Data.OnTurnStart(statusContext);
                }
                
                SequenceManager.Instance.UnitViews[unit].StatusFrameView.Refresh(unit.StatusInstances);
            }

            foreach (Unit.Unit unit in _units.Where(x => x.CurrentTeam == team).ToList())
            {
                unit.Cost = unit.MaxCost;
                SequenceManager.Instance.UnitViews[unit].DrawChargeCost();
            }

            await SequenceManager.Instance.Play();
            
            if (await CheckDead()) return;

            IsBusy = false;
            
            
            
            if (CurrentTeam == Team.Enemy)
            {
                EnemyAILogic().Forget();
            }
        }

        private async UniTaskVoid EnemyAILogic()
        {
            await UniTask.Delay(1000);
            foreach (Unit.Unit unit in _units.Where(x => x.CurrentTeam == CurrentTeam).ToList())
            {
                while (unit.TryGetSkill(out SkillInstance instance))
                {
                    List<Unit.Unit> target = new List<Unit.Unit>();
                    if (_units.Where(x => x.CurrentTeam == Team.Player).ToList().Count <= 0) 
                        break;
                    
                    
                    switch (instance.data.TargetType)
                    {
                        case TargetType.AllAllies:
                            target = GetUnits(unit.CurrentTeam, true);
                            break;
                        case TargetType.Opponent:
                            // 플레이어 쪽 살아 있는 유닛 중 랜덤으로 노린다
                            List<Unit.Unit> opponents = _units.Where(x => x.CurrentTeam == Team.Player && x.Health > 0 && !x.IsDead).ToList();
                            if (opponents.Count > 0)
                                target.Add(opponents[Random.Range(0, opponents.Count)]);
                            break;
                        case TargetType.AllEnemies:
                            target = _units.Where(x => x.CurrentTeam != unit.CurrentTeam).ToList();
                            break;
                        case TargetType.Self:
                            target.Add(unit);
                            break;
                        case TargetType.Ally:
                            target.Add(_units.Where(x => x.CurrentTeam == Team.Player).ToList()[0]);
                            break;
                    }

                    List<Transform> targetTrms =
                        target.Select(x => SequenceManager.Instance.UnitViews[x].transform).ToList();
                    
                    if (target.Count > 0)
                    {
                        
                        SelectController.Instance.HoverSkillView(instance, CurrentViewType.Info);
                        await EnemyTargetManager.Instance.AnchorTargets(SequenceManager.Instance.UnitViews[unit].transform, targetTrms);
                        SelectController.Instance.UnHoverSkillView(CurrentViewType.Info);
                        EnemyTargetManager.Instance.DeActiveTarget();
                        SkillCommand command = new SkillCommand(unit, target, instance);
                        Submit(command);
                    }
                    await UniTask.WaitUntil(() => !IsBusy || _battleEnded);
                    if (_battleEnded) return;
                }
            }
            await UniTask.Delay(1000);
            EndTurn();
        }

        public void EndTurn() => EndTurnAsync().Forget();

        private async UniTask EndTurnAsync()
        {
            if (_battleEnded || IsBusy || SeizeMainManager.Instance.CurrentEnable) return;
            if (CurrentTeam == Team.Ready)
            {
                BeginTurn(Team.Player).Forget();
                return;
            }
            IsBusy = true;
            var endingUnits = _units.Where(x => x.CurrentTeam == CurrentTeam).ToList();
            foreach (Unit.Unit unit in endingUnits)
            {
                if (!SequenceManager.Instance.UnitViews.TryGetValue(unit, out UnitView view)) continue;
                foreach (StatusInstance instance in unit.StatusInstances.ToList())
                {
                    StatusContext ctx = new StatusContext();
                    ctx.Owner = unit;
                    ctx.Sender = unit;
                    ctx.Instance = instance;
                    instance.Data.OnTurnEnd(ctx);
                }
                
                foreach (SkillInstance instance in unit.SkillInstances)
                {
                    instance.usedThisTurn = 0;
                    instance.cooldownLeft = Mathf.Max(0, instance.cooldownLeft - 1);
                }
                
                PassiveContext ctx2 = new PassiveContext();
                unit.TriggerPassives(PassiveTrigger.OnTurnEnd, ctx2);
                view.StatusFrameView.Refresh(unit.StatusInstances);
            }

            foreach (Unit.Unit unit in endingUnits)
                unit.AdvanceFrostImmunity();

            if (!await CheckDead())
            {
                BeginTurn(CurrentTeam == Team.Player ? Team.Enemy : Team.Player).Forget();
            }
        }
        
        public void RegisterUnit(Unit.Unit unit) => _units.Add(unit);
        
        public void RemoveUnit(Unit.Unit unit) => _units.Remove(unit);

        public void MoveToDead(Unit.Unit unit)
        {
            _units.Remove(unit);
            if (!_deadUnits.Contains(unit)) _deadUnits.Add(unit);
        }

        public List<Unit.Unit> GetDeadUnits() => _deadUnits.ToList();
        public List<Unit.Unit> GetDeadUnits(Team team) => _deadUnits.Where(x => x.CurrentTeam == team).ToList();

        public void CleanupDeadUnits(Team team)
        {
            foreach (Unit.Unit dead in GetDeadUnits(team))
                CleanupUnit(dead);
        }

        public void CleanupUnit(Unit.Unit unit)
        {
            if (unit == null) return;
            _units.Remove(unit);
            _deadUnits.Remove(unit);

            if (!SequenceManager.Instance.UnitViews.TryGetValue(unit, out Unit.UnitView view)) return;

            SelectController.Instance.CloseAll();
            if (!IsBusy && CurrentTeam == Team.Player) SelectController.Instance.ReturnAll();

            SequenceManager.Instance.UnregisterUnit(unit);
            if (view != null) view.Cleanup();
        }
        
        public int UnitCount(Team team)
        {
            return _units.Where(x => x.CurrentTeam == team).ToList().Count;
        }
        
        public List<Unit.Unit> GetUnits(Team team, bool ally) => _units.Where(x => ally ? x.CurrentTeam == team : x.CurrentTeam != team).ToList();

        public List<Unit.Unit> GetUnits() => _units.ToList();
        public bool Submit(ICommand command)
        {
            if (IsBusy) return false;
            if (CurrentTurn == 0) return false;
            if (!command.CanExecute()) return false;
            command.Execute();
            WaitEffectAsync().Forget();
            return true;
        }

        private async UniTaskVoid  WaitEffectAsync()
        {
            IsBusy = true;
            if (CurrentTeam == Team.Player)
            {
                SelectController.Instance.CloseAll();
                StatusDescriptionManager.Instance.EnableRayCast(false);
            }
            await UniTask.WaitUntil(() => !SequenceManager.Instance.IsPlaying);
            bool battleEnded = await CheckDead();

            if (!battleEnded) IsBusy = false;
            if (CurrentTeam == Team.Player)
            {
                if (!battleEnded) SelectController.Instance.ReturnAll();
                StatusDescriptionManager.Instance.EnableRayCast(true);
            }
        }

        private async UniTask<bool> CheckDead()
        {
            if (_battleEnded) return true;
            List<Unit.Unit> newlyDead = new List<Unit.Unit>();
            foreach (Unit.Unit unit in _units.ToList())
            {
                if (unit.Health > 0 || unit.IsDead) continue;
                SequenceManager.Instance.UnitViews[unit].DeadMotion();
                deadPlayer.PlayFeedbacks();
                newlyDead.Add(unit);
            }

            foreach (Unit.Unit dead in newlyDead)
                dead.TriggerPassives(PassiveTrigger.OnDeath, new PassiveContext());

            foreach (Unit.Unit dead in newlyDead)
            {
                if (dead.Summoner == null) continue;

                foreach (Unit.Unit ally in GetUnits(dead.CurrentTeam, true))
                {
                    if (ally.Health > 0 && !ally.IsDead)
                        ally.TriggerPassives(PassiveTrigger.OnAlliedSummonLost, new PassiveContext(dead, 0));
                }
            }

            var sequence = SequenceManager.Instance;
            if (newlyDead.Count > 0)
            {
                if (sequence.IsPlaying)
                    await UniTask.WaitUntil(() => !sequence.IsPlaying);
                else if (sequence.HasPendingActions)
                    await sequence.Play();
            }

            if (_units.Where(x => x.CurrentTeam == Team.Player).ToList().Count <= 0)
            {
                IsBusy = true;
                _battleEnded = true;
                SelectController.Instance.CloseAll();
                BattleSetup.Instance.FadeOutBgm();
                defeatSystem.OpenDefeatFrame();
                return true ;
            }

            if (_units.Where(x => x.CurrentTeam == Team.Enemy).ToList().Count <= 0)
            {
                IsBusy = true;
                _battleEnded = true;
                SelectController.Instance.CloseAll();
                bool clearedRun = gameData.IsFinalStage;
                BattleSetup.Instance.FadeOutBgm();
                winSystem.OpenWinFrame(clearedRun);

                gameData.currentChainCount = gameData.currentChainCount.Select(x => x == 1 ? 0 : x).ToArray();

                if (clearedRun)
                    SeungChunManager.RecordClear(gameData);
                else
                    gameData.AdvanceStage();

                return true;
            }

            foreach (Unit.Unit dead in newlyDead.Where(x => !x.Data.isMain))
                SequenceManager.Instance.UnitViews[dead].Vanish(() => CleanupUnit(dead));
            return false;
        }
    }
}
