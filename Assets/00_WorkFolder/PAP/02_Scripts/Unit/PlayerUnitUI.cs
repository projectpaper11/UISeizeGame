using _00_WorkFolder.PAP._02_Scripts.Skill;

namespace _00_WorkFolder.PAP._02_Scripts.Unit
{
    public class PlayerUnitUI : AbstractUnitUI
    {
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