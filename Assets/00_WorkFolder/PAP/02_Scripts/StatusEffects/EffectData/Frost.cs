using _00_WorkFolder.KJS._00.Scripts.EffectData;
using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.PresentActions;
using MoreMountains.Feedbacks;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.StatusEffects.EffectData
{
    [CreateAssetMenu(fileName = "Frost", menuName = "StatusEffects/Frost")]
    public class Frost : AbstractStatusSO
    {
        private const int FreezeThreshold = 10;
        private const int StacksAfterStunt = 0;
        [SerializeField] private Stunt actionBlockStatus;
        [SerializeField] private Sprite frozenShell;
        [SerializeField] private MMF_Player freezeImpact;

        public override bool ShowMaxStackInDescription => false;

        public override string GetDescription(StatusInstance inst) => DefaultDescription();

        public override string DefaultDescription() =>
            $"{FreezeThreshold}스택 도달 시 스택 전부 소모, 행동 불가.\n이후 한 턴간 서리가 쌓이지 않음.";

        public override void OnStackChanged(StatusContext ctx)
        {
            if (ctx.Instance.Stacks < FreezeThreshold || actionBlockStatus == null ||
                !ctx.Owner.StatusInstances.Contains(ctx.Instance) || !ctx.Owner.TryStartFrostImmunity())
                return;

            StatusInstance actionBlock = ctx.Owner.AddStatusInstance(actionBlockStatus, 1, ctx.Sender);
            var sequence = SequenceManager.Instance;
            if (sequence != null && sequence.UnitViews.TryGetValue(ctx.Owner, out var view))
                sequence.Append(new FreezeAction(view, actionBlock, frozenShell, freezeImpact));
        }

        public override void OnTurnEnd(StatusContext ctx)
        {
            if (ctx.Instance.Stacks >= FreezeThreshold)
                ctx.Instance.Stacks = StacksAfterStunt;
        }
    }
}
