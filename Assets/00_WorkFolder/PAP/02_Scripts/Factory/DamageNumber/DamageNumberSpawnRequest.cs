
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.Factory.DamageNumber
{
    public readonly struct DamageNumberSpawnRequest
    {
        public readonly Vector3 position;
        public readonly int damage;
        public readonly string text;

        public DamageNumberSpawnRequest(Vector3 pos, int damage)
        {
            position = pos;
            this.damage = damage;
            text = null;
        }

        public DamageNumberSpawnRequest(Vector3 pos, string text)
        {
            position = pos;
            damage = 0;
            this.text = text;
        }
    }
}
