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

        public DamageNumberAction(Vector3 position, int damage, Transform targetTrm)
        {
            this.position = position;
            this.damage = damage;
            this.targetTrm = targetTrm;
        }
        
        public override UniTask Play(SequenceManager sequence)
        {
            DamageNumberSpawnRequest request = new DamageNumberSpawnRequest(position + new Vector3(Random.Range(-1f,1f),-1,0), damage, targetTrm);
            Factories.GetFactory<DamageNumber, DamageNumberSpawnRequest>().Create(request);
            return UniTask.CompletedTask;
        }
    }
}