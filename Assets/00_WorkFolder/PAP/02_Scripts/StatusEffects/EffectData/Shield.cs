using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.StatusEffects.EffectData
{
    [CreateAssetMenu(fileName = "Shield", menuName = "StatusEffects/Shield")]
    public class Shield : AbstractStatusSO
    {
        public override string GetDescription(StatusInstance instance) =>
            $"\uD53C\uD574\uB97C {instance.Stacks}\uB9CC\uD07C \uD761\uC218\uD569\uB2C8\uB2E4.";

        public override string DefaultDescription() =>
            "\uC2A4\uD0DD\uB9CC\uD07C \uD53C\uD574\uB97C \uD761\uC218\uD569\uB2C8\uB2E4.";
    }
}
