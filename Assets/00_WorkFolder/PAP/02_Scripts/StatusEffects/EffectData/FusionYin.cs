using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.PresentActions;
using _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects;
using _00_WorkFolder.PAP._02_Scripts.Unit;
using UnityEngine;
using Scriptables.Styles;
using Scriptables.Animations.Appearances.Built_in;

namespace _00_WorkFolder.PAP._02_Scripts.StatusEffects.EffectData
{
    [CreateAssetMenu(fileName = "FusionYin", menuName = "StatusEffects/FusionYin", order = 0)]
    public class FusionYin : AbstractStatusSO
    {
        public override string GetDescription(StatusInstance inst) => $"만물은 순환하며 흐름을 따르며\n\n만일 합일을 모두 쌓으면...";
        public override string DefaultDescription() => $"만물은 순환하며 흐름을 따르며\n\n만일 합일을 모두 쌓으면...";

    }
}