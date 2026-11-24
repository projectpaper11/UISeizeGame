using _00_WorkFolder.PAP._02_Scripts.Skill.Select;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

namespace _00_WorkFolder.PAP._02_Scripts.Unit
{
    public class BossUnitView : UnitView
    {

        protected override void Update()
        {
        }

        protected override void InitEnemyUI()
        {
            UnitUI = transform.AddComponent<BossUnitUI>();
        }
    }
}
