using System.Collections.Generic;
using System.Linq;
using _00_WorkFolder.PAP._02_Scripts.Factory;
using _00_WorkFolder.PAP._02_Scripts.Factory.Passive;
using _00_WorkFolder.PAP._02_Scripts.Factory.Skill;
using _00_WorkFolder.PAP._02_Scripts.Passive;
using _00_WorkFolder.PAP._02_Scripts.Skill;
using _00_WorkFolder.PAP._02_Scripts.Skill.Select;
using _00_WorkFolder.PAP._02_Scripts.UI;
using DG.Tweening;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.Unit
{
    public abstract class AbstractUnitUI : MonoBehaviour
    {

        protected int index;
        public Dictionary<SkillInstance, SkillView> SkillViews { get; private set; } = new Dictionary<SkillInstance, SkillView>();
        public PassiveSelectController PassiveViewController { get; private set; }
        
        private int count = 0;
        private UnitView _unitView;

        public virtual void Initialize(Unit unit, UnitView unitView)
        {
            _unitView = unitView;
            foreach (SkillInstance instance in unit.SkillInstances)
            {
                SkillViewSpawnRequest requestSkillView = new SkillViewSpawnRequest(
                    SelectController.Instance.SkillSelectTrm, instance,
                    unitView.transform.position + new Vector3(-4.1f, 1.5f - count++, 0f)
                    ,index,unit);
                SkillView view = Factories.GetFactory<SkillView, SkillViewSpawnRequest>().Create(requestSkillView);
                SkillViews[instance] = view;
            }

            PassiveSelectSpawnRequest requestPassive = new PassiveSelectSpawnRequest(
                SelectController.Instance.SkillSelectTrm, unit.PassiveInstances,
                unitView.transform.position + new Vector3(12.5f, 0f, 0f));
            PassiveViewController = Factories.GetFactory<PassiveSelectController, PassiveSelectSpawnRequest>().Create(requestPassive);
        }

        public abstract void Open();
        public abstract void Close();

        public void RemoveSkill(SkillInstance instance)
        {
            if (!SkillViews.Remove(instance)) return;   // 이 유닛 스킬이 아니면 count 를 건드리지 않는다

            // 빠진 칸 아래 카드들을 위로 당겨서 count 와 칸 위치를 맞춘다 (안 당기면 다음 스킬이 마지막 카드와 겹침)
            count = 0;
            foreach (SkillView view in SkillViews.Values.Where(v => v != null).OrderByDescending(v => v.SlotPos.y))
                view.ShiftTo(SlotPos(count++));
        }

        public void AddSkill(SkillInstance instance, SkillView skillView)
        {
            SkillViews.Add(instance, skillView);
            skillView.MoveTargetPos(SlotPos(count++));
            skillView.ChangeViewType();
        }

        private Vector3 SlotPos(int i) => _unitView.transform.position + new Vector3(-4.1f, 1.5f - i);

        public void ClearAllUI()
        {
            // 죽을 때(DeadMotion) 한 번 지운 뒤 CleanupUnit 으로 또 불릴 수 있어서 이미 지운 건 건너뛴다
            foreach (SkillView view in SkillViews.Values)
            {
                if (view != null) Destroy(view.gameObject);
            }
            SkillViews.Clear();
            if (PassiveViewController != null) Destroy(PassiveViewController.gameObject);
        }

        // 닫혀서 카드 옆에 보이는 스킬·패시브 조각도 유닛과 같이 어둡게
        public void SetDim(bool dim)
        {
            foreach (SkillView view in SkillViews.Values)
            {
                if (view != null) view.SetDim(dim);
            }
            if (PassiveViewController != null) PassiveViewController.SetDim(dim);
        }

        public void RefreshPassive(List<PassiveInstance> passives, int index = 0)
        {
            PassiveViewController.Refresh(passives, index);
        }
    }
}