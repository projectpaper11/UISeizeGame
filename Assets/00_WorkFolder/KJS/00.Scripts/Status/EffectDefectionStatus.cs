using _00_WorkFolder.PAP._02_Scripts.StatusEffects;
using UnityEngine;

namespace _00_WorkFolder.KJS._00.Scripts.Status
{
    [CreateAssetMenu(fileName = "EffectDefection", menuName = "StatusEffects/EffectDefection", order = 0)]
    
    public class EffectDefectionStatus : AbstractStatusSO
    {
        public override string GetDescription(StatusInstance inst) => $" 디버프를 부여할 때 소모하고 디버프를 부여받지 않음.";
        
        public override string DefaultDescription() => $" 디버프를 부여할 때 소모하고 디버프를 부여받지 않음.";

        public override void OnBuffAdded(StatusContext ctx)
        {
            base.OnBuffAdded(ctx);
        }

        public override void OnBuffRemoved(StatusContext ctx)
        {
            base.OnBuffRemoved(ctx); 
        }
    }
}