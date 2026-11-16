using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using UnityEngine;
using Scriptables.Styles;
using Scriptables.Animations.Appearances.Built_in;

namespace _00_WorkFolder.PAP._02_Scripts.StatusEffects.EffectData
{
    [CreateAssetMenu(fileName = "Swift", menuName = "StatusEffects/Swift", order = 0)]
    public class Swift : AbstractStatusSO
    {
        public override string GetDescription(StatusInstance inst) => $"스킬 사용 시 비용이 증가하지 않음";
        public override string DefaultDescription() => $"스킬 사용 시 비용이 증가하지 않음";
    }
}