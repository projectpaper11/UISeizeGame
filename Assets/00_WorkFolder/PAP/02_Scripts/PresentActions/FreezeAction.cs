using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.StatusEffects;
using _00_WorkFolder.PAP._02_Scripts.Unit;
using Cysharp.Threading.Tasks;
using MoreMountains.Feedbacks;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.PresentActions
{
    public sealed class FreezeAction : PresentAction
    {
        private readonly UnitView _view;
        private readonly StatusInstance _actionBlock;
        private readonly Sprite _shell;
        private readonly MMF_Player _impact;

        public FreezeAction(UnitView view, StatusInstance actionBlock, Sprite shell, MMF_Player impact)
        {
            _view = view;
            _actionBlock = actionBlock;
            _shell = shell;
            _impact = impact;
        }

        public override UniTask Play(SequenceManager sequence)
        {
            if (!_view || _actionBlock.owner.IsDead || !_actionBlock.owner.StatusInstances.Contains(_actionBlock))
                return UniTask.CompletedTask;

            Vector3 center = _view.ShowFrozenIce(_shell, _actionBlock);
            return new FeedbackAction(_impact, center, Quaternion.identity).Play(sequence);
        }
    }
}
