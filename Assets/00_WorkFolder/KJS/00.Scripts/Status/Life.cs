using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.PresentActions;
using _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects;
using _00_WorkFolder.PAP._02_Scripts.StatusEffects;
using UnityEngine;
using Scriptables.Styles;
using Scriptables.Animations.Appearances.Built_in;

namespace _00_WorkFolder.KJS._00.Scripts.EffectData
{
    [CreateAssetMenu(fileName = "Life", menuName = "StatusEffects/Life", order = 0)]
    public class Life : AbstractStatusSO
    {
        [SerializeField] private AbstractStatusSO targetStatus;

        public override string GetDescription(StatusInstance inst) =>
            $"\ud134 \uc2dc\uc791 \uc2dc \uccb4\ub825\uc744 ({inst.Stacks} \u00d7 \ud798 \uc2a4\ud0dd)\ub9cc\ud07c \ud68c\ubcf5\ud569\ub2c8\ub2e4.";

        public override string DefaultDescription() =>
            "\ud134 \uc2dc\uc791 \uc2dc \uccb4\ub825\uc744 (\uc0dd\uba85\uccb4 \uc2a4\ud0dd \u00d7 \ud798 \uc2a4\ud0dd)\ub9cc\ud07c \ud68c\ubcf5\ud569\ub2c8\ub2e4.";

        public override void OnTurnStart(StatusContext ctx)
        {
            var owner = ctx.Owner;
            var strength = owner.StatusInstances.Find(instance => instance.Data == targetStatus);
            int healing = ctx.Instance.Stacks * (strength?.Stacks ?? 0);
            int previousHealth = owner.Health;
            if (healing <= 0 || previousHealth <= 0 || previousHealth >= owner.MaxHealth)
                return;

            int health = owner.TakeHeal(healing, new EffectContext(owner, owner));
            var sequence = SequenceManager.Instance;
            if (!sequence.UnitViews.TryGetValue(owner, out var view))
                return;

            sequence.Append(new DrawHealthAction(view, health));
            sequence.Append(new DamageNumberAction(view.transform.position, health - previousHealth, view.transform, Color.cyan));
        }
    }
}
