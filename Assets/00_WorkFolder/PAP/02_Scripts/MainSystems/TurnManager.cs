using System.Collections.Generic;
using System.Linq;
using _00_WorkFolder.PAP._02_Scripts.Commands;
using _00_WorkFolder.PAP._02_Scripts.Passive;
using _00_WorkFolder.PAP._02_Scripts.StatusEffects;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.MainSystems
{
    public class TurnManager : MonoBehaviour
    {
        public static TurnManager Instance { get; private set; }

        public Team CurrentTeam { get; private set; } = Team.Enemy;
        
        public bool IsBusy { get; private set; }
        
        public int CurrentTurn { get; private set; }
        
        private List<Unit.Unit> _units = new List<Unit.Unit>();

        private void Awake() => Instance = this;

        public void BeginTurn(Team team)
        {
            IsBusy = true;
            CurrentTeam = team;
            CurrentTurn++;

            foreach (Unit.Unit unit in _units.Where(x => x.CurrentTeam == team).ToList())
            {
                PassiveContext ctx = new PassiveContext();
                unit.TriggerPassives(PassiveTrigger.OnTurnStarted, ctx);

                foreach (StatusInstance instance in unit.StatusInstances)
                {
                    StatusContext statusContext = new StatusContext();
                    statusContext.Owner = unit;
                    statusContext.Instance = instance;
                    instance.Data.OnTurnStart(statusContext);
                }
            }
            
            foreach (Unit.Unit unit in _units.Where(x => x.CurrentTeam == team).ToList())
                unit.Cost = unit.MaxCost;
            IsBusy = false;
            
            
            if (CurrentTeam == Team.Enemy)
            {
                EnemyAILogic();
            }
        }

        private void EnemyAILogic()
        {
        }

        public void EndTurn()
        {
            BeginTurn(CurrentTeam == Team.Player ? Team.Enemy : Team.Player);
        }
        
        public void RegisterUnit(Unit.Unit unit) => _units.Add(unit);
        
        public int UnitCount(Team team)
        {
            return _units.Where(x => x.CurrentTeam == team).ToList().Count;
        }
        
        public List<Unit.Unit> GetUnits(Team team, bool ally) => _units.Where(x => ally ? x.CurrentTeam == team : x.CurrentTeam != team).ToList();

        public bool Submit(ICommand command)
        {
            if (IsBusy) return false;
            if (!command.CanExecute()) return false;
            command.Execute();
            WaitEffectAsync().Forget();
            return true;
        }

        private async UniTaskVoid  WaitEffectAsync()
        {
            IsBusy = true;
            await UniTask.WaitUntil(() => !SequenceManager.Instance.IsPlaying);
            IsBusy = false;
        }
    }
}