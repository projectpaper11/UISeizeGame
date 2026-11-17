using System.Collections.Generic;
using _00_WorkFolder.KJS._00.Scripts.Dictionary;
using _00_WorkFolder.PAP._02_Scripts.SO;
using _00_WorkFolder.PAP._02_Scripts.UI.StatusEffect;
using _00_WorkFolder.PAP._02_Scripts.Unit;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.MainSystems
{
    public class BattleSetup : MonoBehaviour
    {
        [SerializeField] private CurrentGameDataSO gameData;
        [SerializeField] private Transform playerSpawnPoint;
        [SerializeField] private Transform enemySpawnPoint;
        [SerializeField] private Transform statusViewParent;
        [SerializeField] private StatusFrameView statusViewPrefab;
        [SerializeField] private UnitView viewPrefab;
        [SerializeField] private AudioSource bgmSource;
        [SerializeField] private AudioClip[] normalBattleThemes;
        
        public static BattleSetup Instance { get; private set; }
        
        private void Start()
        {
            SetUp();
            Instance = this;
        }

        private void SetUp()
        {
            SetupUnits();
            SetupBgm();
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
                view.transform.position = playerSpawnPoint.position + new Vector3(addX, 0, 0);
                view.transform.rotation = playerSpawnPoint.rotation;
            }
            else if (team == Team.Enemy)
            {
                view.transform.position = enemySpawnPoint.position +  new Vector3(addX, 0, 0);
                view.transform.rotation = enemySpawnPoint.rotation;
            }
                
            
            view.Initialize(unit, Instantiate(statusViewPrefab, statusViewParent));
            return unit;
        }
    }
}
