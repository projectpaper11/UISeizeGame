using System;
using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.PresentActions;

namespace _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects
{
    [Serializable]
    public class CleanseDebuffsEffect : AbstractSkillEffect
    {
        public int maxCount;
        public override bool Apply(EffectContext context)
        {
            var target = context.target;
            var removed = target.StatusInstances.FindAll(status => status.Data.IsDebuff);
            if (maxCount > 0 && removed.Count > maxCount) removed.RemoveRange(maxCount, removed.Count - maxCount);
            foreach (var status in removed)
            {
                if (target.StatusInstances.Contains(status))
                    target.RemoveStatusInstance(status);
            }

            var sequence = SequenceManager.Instance;
            if (sequence.UnitViews.TryGetValue(target, out var view))
                sequence.Append(new RefreshStatusAction(view.StatusFrameView, target.StatusInstances));
            return true;
        }
    }
}
