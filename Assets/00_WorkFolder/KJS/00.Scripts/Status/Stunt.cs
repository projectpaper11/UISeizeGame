using _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects;
using _00_WorkFolder.PAP._02_Scripts.StatusEffects;
using UnityEngine;
using Scriptables.Styles;
using Scriptables.Animations.Appearances.Built_in;

namespace _00_WorkFolder.KJS._00.Scripts.EffectData
{
    [CreateAssetMenu(fileName = "Stunt", menuName = "StatusEffects/Stunt", order = 0)]
    
    public class Stunt : AbstractStatusSO
    {
        public override string GetDescription(StatusInstance inst) => $"이번 턴 행동 불가. 턴 종료시 소멸";
        
        public override string DefaultDescription() => $"이번 턴 행동 불가. 턴 종료시 소멸";


        public override void OnTurnStart(StatusContext ctx)
        {
            base.OnTurnStart(ctx);
            ctx.Owner.EnableStunt();
        }

        public override void OnTurnEnd(StatusContext ctx)
        {
            ctx.Owner.DisEnableStunt();
            ctx.Owner.RemoveStatusInstance(ctx.Instance); 
        }
    }
}