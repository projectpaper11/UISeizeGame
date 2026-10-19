using _00_WorkFolder.PAP._02_Scripts.Skill;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.Factory.Skill
{
    public readonly struct SkillViewSpawnRequest
    {
        public readonly Transform trm;
        public readonly SkillInstance instance;
        public readonly Vector3 position;
        public readonly int index;
        public readonly Unit.Unit _targetUnit;

        public SkillViewSpawnRequest(Transform trm, SkillInstance inst, Vector3 pos, int index,  Unit.Unit targetUnit)
        {
            this.trm = trm;
            instance = inst;
            position = pos;
            this.index = index;
            _targetUnit = targetUnit;
        }
    }
}
