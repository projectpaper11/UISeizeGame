using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.Factory.DamageNumber
{
    public readonly struct DamageNumberSpawnRequest
    {
        public readonly Vector3 position;
        public readonly int damage;
        public readonly Transform targetTrm;

        public DamageNumberSpawnRequest(Vector3 pos, int damage, Transform targetTrm)
        {
            position = pos;
            this.damage = damage;
            this.targetTrm = targetTrm;
        }
    }
}
