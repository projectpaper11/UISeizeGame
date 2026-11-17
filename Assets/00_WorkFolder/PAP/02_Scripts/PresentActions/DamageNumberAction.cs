using _00_WorkFolder.PAP._02_Scripts.Factory;
using _00_WorkFolder.PAP._02_Scripts.Factory.DamageNumber;
using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using Cysharp.Threading.Tasks;
using DamageNumbersPro;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.PresentActions
{
    public class DamageNumberAction : PresentAction
    {
        private readonly Vector3 position;
        private readonly int damage;
        private readonly Transform targetTrm;
        private readonly Color color;
        private readonly string text;

        public DamageNumberAction(Vector3 position, int damage, Transform targetTrm, Color color = default)
        {
            this.position = position;
            this.damage = damage;
            this.targetTrm = targetTrm;
            if (color == default)
                this.color = Color.white;
            else
                this.color = color;
        }
        
        public DamageNumberAction(Transform target, string text, Color color)
        {
            targetTrm = target;
            this.text = text;
            this.color = color;
        }

        public override UniTask Play(SequenceManager sequence)
        {
            if (text != null && !targetTrm)
                return UniTask.CompletedTask;

            DamageNumberSpawnRequest request = text == null
                ? new DamageNumberSpawnRequest(position + new Vector3(Random.Range(-1f, 1f), 0, 0), damage)
                : new DamageNumberSpawnRequest(targetTrm.position, text);
            DamageNumber inst = Factories.GetFactory<DamageNumber, DamageNumberSpawnRequest>().Create(request);
            inst.SetColor(color);
            return UniTask.CompletedTask;
        }
    }
}