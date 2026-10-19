using _00_WorkFolder.PAP._02_Scripts.Skill;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.Factory.Skill
{
    public class SkillViewFactory : MonoBehaviour, IFactory<SkillView, SkillViewSpawnRequest>
    {
        [SerializeField] private SkillView[] prefabs;

        private void Awake()
        {
            Factories.Register<SkillView, SkillViewSpawnRequest>(this);
        }

        private void OnDestroy()
        {
            Factories.Unregister<SkillView, SkillViewSpawnRequest>();
        }

        public SkillView Create(SkillViewSpawnRequest request)
        {
            SkillView skillView = Instantiate(prefabs[request.index], request.trm);
            skillView.transform.position = request.position;
            skillView.Initialize(request._targetUnit , request.instance);

            return skillView;
        }
    }
}
