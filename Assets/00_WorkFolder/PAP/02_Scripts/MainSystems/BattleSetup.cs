using System.Collections.Generic;
using _00_WorkFolder.PAP._02_Scripts.SO;
using _00_WorkFolder.PAP._02_Scripts.UI.StatusEffect;
using _00_WorkFolder.PAP._02_Scripts.Unit;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.MainSystems
{
    public class BattleSetup : MonoBehaviour
    {
        [SerializeField] private CurrentGameDataSO gameData;
        [SerializeField] private Transform playerSpawnpoint;
        [SerializeField] private Transform enemySpawnpoint;
        [SerializeField] private Transform statusViewParent;
        [SerializeField] private StatusFrameView statusViewPrefab;
        [SerializeField] private UnitView viewPrefab;

        private void Start() => SetUp();

        public void SetUp()
        {
            SetupUnits();
        }

        private void SetupUnits()
        {
            foreach (UnitDataSO data in gameData.TargetUnitList)
            {
                CreateUnit(data,Team.Enemy);
            }

            foreach (UnitDataSO data in gameData.PlayerUnitList)
            {
                CreateUnit(data, Team.Player);
            }
        }

        private void CreateUnit(UnitDataSO data, Team team)
        {
            Unit.Unit unit = new Unit.Unit(data, team);

            UnitView view = Instantiate(viewPrefab);
                
            TurnManager.Instance.RegisterUnit(unit);
            // SequenceManager.Instance.RegisterUnit(unit, view);

            float addX = 0;
            addX = TurnManager.Instance.UnitCount(team) / 2 * 7f;
            if (TurnManager.Instance.UnitCount(team) % 2 == 0)
            {
                addX *= -1;
            }

            if (team == Team.Player)
            {
                view.transform.position = playerSpawnpoint.position + new Vector3(addX, 0, 0);
                view.transform.rotation = playerSpawnpoint.rotation;
            }
            else if (team == Team.Enemy)
            {
                view.transform.position = enemySpawnpoint.position +  new Vector3(addX, 0, 0);
                view.transform.rotation = enemySpawnpoint.rotation;
            }
                
            view.Initialize(unit, Instantiate(statusViewPrefab, statusViewParent));
        }
    }
}