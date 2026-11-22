using System;
using System.Linq;
using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.PresentActions;
using _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects;
using _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects;
using _00_WorkFolder.PAP._02_Scripts.Unit;
using MoreMountains.Feedbacks;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using Scriptables.Styles;
using Scriptables.Animations.Appearances.Built_in;

namespace _00_WorkFolder.PAP._02_Scripts.StatusEffects.EffectData
{
    [CreateAssetMenu(fileName = "Form", menuName = "StatusEffects/Form", order = 0)]
    public class Form : AbstractStatusSO
    {
        private string currentForm;
        public override void OnStackChanged(StatusContext ctx)
        {
            if (ctx.Instance.Stacks >= 4)
            {
                ctx.Instance.Stacks = 1;
            }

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
            ctx.Instance.Stacks - 1));
        }

        public override void ModifierDamage(StatusContext ctx, int currentDamage, out int damage)
        {
            damage = currentDamage;
            if (ctx.Instance.Stacks == 1)
            {
                damage += 5;
            }
            if (ctx.Instance.Stacks == 3)
            {
                damage += 10;
            }
        }

        public override void ModifierTakeDamage(StatusContext ctx, int currentDamage, out int damage)
        {
            damage = currentDamage;
            if (ctx.Instance.Stacks == 2)
            {
                damage = Mathf.Max(0, damage - 5);
            }

            if (ctx.Instance.Stacks == 3)
            {
                damage = Mathf.Max(0, damage + 5);
            }
        }

        public override string GetDescription(StatusInstance inst) => $"현재 자세 - {currentForm}\n\n현재 자세에 따라 효과를 얻음\n원거리 - 가하는 피해+5\n근거리 - 받는 피해-5\n교살 - 가하는 피해 +10, 받는 피해 +5";
        public override string DefaultDescription() => $"(현재상태)\n\n현재 자세에 따라 효과를 얻음\n원거리-가하는 피해+5\n근거리-받는 피해-5\n교살-가하는 피해+10, 받는 피해+5";

    }
}