using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.StatusEffects.EffectData
{
    [CreateAssetMenu(fileName = "Frost", menuName = "StatusEffects/Frost")]
    public class Frost : AbstractStatusSO
    {
        public override string GetDescription(StatusInstance inst) => string.Empty;
        public override string DefaultDescription() => string.Empty;
    }
}
