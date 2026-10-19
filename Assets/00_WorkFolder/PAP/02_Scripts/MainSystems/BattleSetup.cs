using System.Collections.Generic;
using _00_WorkFolder.PAP._02_Scripts.UI.StatusEffect;
using _00_WorkFolder.PAP._02_Scripts.Unit;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.MainSystems
{
    public class BattleSetup : MonoBehaviour
    {
        [SerializeField] private List<SpawnInfo> spawnInfos;
        [SerializeField] private Transform playerSpawnpoint;
        [SerializeField] private Transform enemySpawnpoint;
        [SerializeField] private Transform statusViewParent;
        [SerializeField] private StatusFrameView statusViewPrefab;

        private void Start() => SetUp();

        public void SetUp()
        {
            foreach (SpawnInfo spawnInfo in spawnInfos)
            {
                Unit.Unit unit = new Unit.Unit(spawnInfo.data, spawnInfo.team);

                UnitView view = Instantiate(spawnInfo.prefab);
                
                TurnManager.Instance.RegisterUnit(unit);
                // SequenceManager.Instance.RegisterUnit(unit, view);

                float addX = 0;
                addX = TurnManager.Instance.UnitCount(spawnInfo.team) / 2 * 2;
                if (TurnManager.Instance.UnitCount(spawnInfo.team) % 2 != 0)
                {
                    addX *= -1;
                }

                if (spawnInfo.team == Team.Player)
                {
                    view.transform.position = playerSpawnpoint.position + new Vector3(addX, 0, 0);
                    view.transform.rotation = playerSpawnpoint.rotation;
                }
                else if (spawnInfo.team == Team.Enemy)
                {
                    view.transform.position = enemySpawnpoint.position +  new Vector3(addX, 0, 0);
                    view.transform.rotation = enemySpawnpoint.rotation;
                }
                
                view.Initialize(unit, Instantiate(statusViewPrefab, statusViewParent));
            }
        }
    }
}