using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.Unit;
using Cysharp.Threading.Tasks;

namespace _00_WorkFolder.PAP._02_Scripts.PresentActions
{
    public class KnockbackProfileAction : PresentAction
    {
        private UnitView _view;
        public KnockbackProfileAction(UnitView view)
        {
            _view = view;
        }
        public override UniTask Play(SequenceManager sequence)
        {
            _view.HurtProfile();
            return UniTask.CompletedTask;
        }
    }
}