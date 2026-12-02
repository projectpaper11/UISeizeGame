using UnityEngine;
namespace _00_WorkFolder.PAP._02_Scripts.StatusEffects.EffectData
{
    [CreateAssetMenu(fileName = "Combo", menuName = "StatusEffects/Combo")]
    public class Combo : AbstractStatusSO
    {
        public const int MaximumStacks = 10;
        private const string Description = "이번 턴에 사용한 스킬 수만큼 쌓입니다.\n\n턴 종료 시 소멸";
        private void OnEnable() { MaxStack = MaximumStacks; Temp = true; IsDebuff = false; }
        public override string GetDescription(StatusInstance inst) => Description;
        public override string DefaultDescription() => Description;
        public override void OnTurnEnd(StatusContext ctx) => ctx.Owner.RemoveStatusInstance(ctx.Instance);
    }
}
