using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.PresentActions;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.StatusEffects.EffectData
{
    [CreateAssetMenu(fileName = "Form", menuName = "StatusEffects/Form", order = 0)]
    public class Form : AbstractStatusSO
    {
        private string currentForm;
        public override void OnStackChanged(StatusContext ctx)
        {
            if (ctx.Instance.Stacks >= 4)
                ctx.Instance.Stacks = 1;

            switch (ctx.Instance.Stacks)
            {
                case 1:
                    currentForm = "원거리";
                    break;
                case 2:
                    currentForm = "근거리";
                    break;
                case 3:
                    currentForm = "교살";
                    break;
            }


            SequenceManager.Instance.Append(new ChangeProfileAction(SequenceManager.Instance.UnitViews[ctx.Instance.owner],
            ctx.Instance.Stacks-1));
            SequenceManager.Instance.Append(
                new RefreshStatusAction(SequenceManager.Instance.UnitViews[ctx.Instance.owner].StatusFrameView,
            ctx.Instance.owner.StatusInstances));
        }
        public override void ModifierDamage(StatusContext ctx, int currentDamage, out int damage)
        {
            damage = currentDamage;
            if (ctx.Instance.Stacks == 1)
                damage += 2;
            if (ctx.Instance.Stacks == 3)
                damage += 5;
        }

        public override void ModifierTakeDamage(StatusContext ctx, int currentDamage, out int damage)
        {
            damage = currentDamage;
            if (ctx.Instance.Stacks == 2)
                damage -= 2;
            if (ctx.Instance.Stacks == 3)
                damage += 3;
        }

        public override string GetDescription(StatusInstance inst) => $"현재 자세 - {currentForm}\n\n자세에 따라 다음 효과를 얻음.\n원거리 - 가하는 피해 +2\n근거리 - 받는 피해 -2\n교살 - 가하는 피해 +5, 받는 피해+3";
        public override string DefaultDescription() => $"피격시 받는 피해량 +(스택)";

    }
}