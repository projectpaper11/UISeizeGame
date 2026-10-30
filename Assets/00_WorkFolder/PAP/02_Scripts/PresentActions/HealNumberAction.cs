using _00_WorkFolder.PAP._02_Scripts.Factory;
using _00_WorkFolder.PAP._02_Scripts.Factory.DamageNumber;
using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using Cysharp.Threading.Tasks;
using DamageNumbersPro;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.PresentActions
{
    public class HealNumberAction : PresentAction
    {
        private readonly Vector3 position;
        private readonly int damage;
        private readonly Transform targetTrm;

        public HealNumberAction(Vector3 position, int damage, Transform targetTrm)
        {
            this.position = position;
            this.damage = damage;
            this.targetTrm = targetTrm;
        }
        
        public override UniTask Play(SequenceManager sequence)
        {
            DamageNumberSpawnRequest request = new DamageNumberSpawnRequest(position + new Vector3(Random.Range(-1f,1f),0,0), damage);
            DamageNumber inst = Factories.GetFactory<DamageNumber, DamageNumberSpawnRequest>().Create(request);
            inst.SetColor(new Color(0,1,0,1));
            return UniTask.CompletedTask;
        }
    }
}