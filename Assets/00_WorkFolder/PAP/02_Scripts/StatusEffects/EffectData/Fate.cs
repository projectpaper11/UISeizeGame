using _00_WorkFolder.PAP._02_Scripts.Effect;
using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.PresentActions;
using _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects;
using _00_WorkFolder.PAP._02_Scripts.SO;
using _00_WorkFolder.PAP._02_Scripts.UI;
using Cysharp.Threading.Tasks;
using MoreMountains.Feedbacks;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.StatusEffects.EffectData
{
    [CreateAssetMenu(fileName = "Fate", menuName = "StatusEffects/Fate", order = 0)]
    public class Fate : AbstractStatusSO
    {
        [SerializeField] UnitDataSO targetData;
        [SerializeField] MMF_Player effectPrefab;
        public override void OnTakeDamage(StatusContext ctx)
        {
            if (ctx.Owner.Health <= 0)
            {
                int health = ctx.Owner.TakeHeal(1, new EffectContext());
                DrawHealthAction drawAction = new DrawHealthAction(SequenceManager.Instance.UnitViews[ctx.Owner], health);
                SequenceManager.Instance.Append(drawAction);
            }
        }

        public override void OnTurnEnd(StatusContext ctx)
        {
            if (ctx.Owner.Health == 1)
                TransformAsync(ctx.Owner).Forget();
        }

        // 대사를 먼저 보여 주고, 다 넘긴 뒤에 변신 연출과 2페이즈 보스가 나온다.
        // 대사 중에는 TurnManager.BeginTurn이 기다리므로 다음 턴은 변신 뒤에 시작된다.
        private async UniTaskVoid TransformAsync(Unit.Unit owner)
        {
            if (StoryInterlude.Instance != null)
                await StoryInterlude.Instance.PlaySecondPhaseAsync();

            if (!SequenceManager.Instance.UnitViews.TryGetValue(owner, out var view) || !view) return;
            view.Vanish(() => TurnManager.Instance.CleanupUnit(owner));
            MMF_Player effect = Instantiate(effectPrefab, view.transform.position, Quaternion.identity);
            effect.PlayFeedbacks();
            MapManager.Instance.EffectOpenBackground();
            BattleSetup.Instance.CreateBoss(targetData, Team.Enemy);
        }

        public override string GetDescription(StatusInstance inst) => $"체력이 0이 되지 않음";
        public override string DefaultDescription() => $"체력이 0이 되지 않음";

    }
}