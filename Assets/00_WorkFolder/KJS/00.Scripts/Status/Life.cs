using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.PresentActions;
using _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects;
using _00_WorkFolder.PAP._02_Scripts.StatusEffects;
using _00_WorkFolder.PAP._02_Scripts.StatusEffects.EffectData;
using DG.Tweening;
using UnityEngine;

namespace _00_WorkFolder.KJS._00.Scripts.EffectData
{
    [CreateAssetMenu(fileName = "Life", menuName = "StatusEffects/Life", order = 0)]
    
    public class Life : AbstractStatusSO
    {
        [SerializeField]private AbstractStatusSO targetStatus;
        public override string GetDescription(StatusInstance inst) => $"매턴 시작마다 체력을 {inst.Stacks} * 힘 만큼 회복.";
        
        public override string DefaultDescription() => $"매턴 시작마다 체력을 (스택 * 힘)만큼 회복.";


        public override void OnTurnStart(StatusContext ctx)
        {
            var strength = ctx.Owner.StatusInstances.Find(x => x.Data == targetStatus);
            if (strength != null)
            {
                EffectContext effectCtx = new EffectContext();
                int healAmount = ctx.Instance.Stacks * strength.Stacks;
                ctx.Owner.TakeHeal(healAmount,effectCtx);
            }
            
            RefreshStatusAction refreshStatusAction = new RefreshStatusAction(
                SequenceManager.Instance.UnitViews[ctx.Owner].StatusFrameView, ctx.Owner.StatusInstances);
            SequenceManager.Instance.Append(refreshStatusAction);
        }
    }
}