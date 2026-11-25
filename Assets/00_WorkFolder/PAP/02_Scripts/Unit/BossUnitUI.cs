using _00_WorkFolder.PAP._02_Scripts.Factory;
using _00_WorkFolder.PAP._02_Scripts.Factory.Passive;
using _00_WorkFolder.PAP._02_Scripts.Factory.Skill;
using _00_WorkFolder.PAP._02_Scripts.Skill;
using _00_WorkFolder.PAP._02_Scripts.Skill.Select;
using _00_WorkFolder.PAP._02_Scripts.UI;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.Unit
{
    public class BossUnitUI : AbstractUnitUI
    {
        public override void Initialize(Unit unit, UnitView unitView)
        {
            index = 2;
            _unitView = unitView;
            foreach (SkillInstance instance in unit.SkillInstances)
            {
                SkillViewSpawnRequest requestSkillView = new SkillViewSpawnRequest(
                    SelectController.Instance.SkillSelectTrm, instance,
                    unitView.transform.position + new Vector3(-8.5f, 2f - count++ * 2.2f, 0f)
                    , index, unit);
                SkillView view = Factories.GetFactory<SkillView, SkillViewSpawnRequest>().Create(requestSkillView);
                view.transform.localScale = new Vector3(1.25f, 1.25f, 1.25f);
                view.transform.eulerAngles = new Vector3(0, 0, -5 + 2.5f * count);
                SkillViews[instance] = view;
            }

            PassiveSelectSpawnRequest requestPassive = new PassiveSelectSpawnRequest(
                SelectController.Instance.SkillSelectTrm, unit.PassiveInstances,
                unitView.transform.position + new Vector3(12.5f, 0f, 0f));
            PassiveViewController = Factories.GetFactory<PassiveSelectController, PassiveSelectSpawnRequest>().Create(requestPassive);
        }

        public override void Open()
        {
            foreach (SkillView view in SkillViews.Values)
            {
                view.OpenView();
            }
            
            PassiveViewController.Open();
        }

        public override void Close()
        {
            foreach (SkillView view in SkillViews.Values)
            {
                view.CloseView();
            }
            
            PassiveViewController.Close();
        }
    }
}