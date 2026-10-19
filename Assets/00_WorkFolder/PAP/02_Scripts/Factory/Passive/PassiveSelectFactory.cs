using _00_WorkFolder.PAP._02_Scripts.UI;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.Factory.Passive
{
    public class PassiveSelectFactory : MonoBehaviour, IFactory<PassiveSelectController, PassiveSelectSpawnRequest>
    {
        [SerializeField] private PassiveSelectController prefab;

        private void Awake()
        {
            Factories.Register<PassiveSelectController, PassiveSelectSpawnRequest>(this);
        }

        private void OnDestroy()
        {
            Factories.Unregister<PassiveSelectController, PassiveSelectSpawnRequest>();
        }

        public PassiveSelectController Create(PassiveSelectSpawnRequest request)
        {
            PassiveSelectController skillView = Instantiate(prefab, request.trm);
            skillView.transform.position = request.position;
            skillView.Initialize(request.instance);

            return skillView;
        }
    }
}
