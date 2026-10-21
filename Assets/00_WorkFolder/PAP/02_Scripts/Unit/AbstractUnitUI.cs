using System.Collections.Generic;
using _00_WorkFolder.PAP._02_Scripts.Factory;
using _00_WorkFolder.PAP._02_Scripts.Factory.Passive;
using _00_WorkFolder.PAP._02_Scripts.Factory.Skill;
using _00_WorkFolder.PAP._02_Scripts.Passive;
using _00_WorkFolder.PAP._02_Scripts.Skill;
using _00_WorkFolder.PAP._02_Scripts.Skill.Select;
using _00_WorkFolder.PAP._02_Scripts.UI;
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
                    unitView.transform.position + new Vector3(-4.4f, 1.5f - count++, 0f)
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
            SkillViews.Remove(instance);
            count--;
        }

        public void AddSkill(SkillInstance instance, SkillView skillView)
        {
            SkillViews.Add(instance, skillView);
            skillView.MoveTargetPos(_unitView.transform.position + new Vector3(-4.4f, 1.5f - count++));
            skillView.ChangeViewType();
        }

        public void RefreshPassive(List<PassiveInstance> passives, int index = 0)
        {
            PassiveViewController.Refresh(passives, index);
        }
    }
}