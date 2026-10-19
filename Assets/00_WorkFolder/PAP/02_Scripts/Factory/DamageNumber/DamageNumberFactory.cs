using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.Factory.DamageNumber
{
    public class DamageNumberFactory : MonoBehaviour, IFactory<DamageNumbersPro.DamageNumber, DamageNumberSpawnRequest>
    {
        [SerializeField] private DamageNumbersPro.DamageNumber prefab;

        private void Awake()
        {
            Factories.Register<DamageNumbersPro.DamageNumber, DamageNumberSpawnRequest>(this);
        }

        private void OnDestroy()
        {
            Factories.Unregister<DamageNumbersPro.DamageNumber, DamageNumberSpawnRequest>();
        }

        public DamageNumbersPro.DamageNumber Create(DamageNumberSpawnRequest request)
        {
            DamageNumbersPro.DamageNumber number = prefab.Spawn(request.position, request.damage, request.targetTrm);
            return number;
        }
    }
}
