using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.Unit;
using Cysharp.Threading.Tasks;

namespace _00_WorkFolder.PAP._02_Scripts.PresentActions
{
    public class DrawHealthAction : PresentAction
    {
        private UnitView _view;
        private int _health;
        public DrawHealthAction(UnitView view, int health)
        {
            _view = view;
            _health = health;
        }
        public override UniTask Play(SequenceManager sequence)
        {
            _view.DrawHealth(_health);
            return UniTask.CompletedTask;
        }
    }
}