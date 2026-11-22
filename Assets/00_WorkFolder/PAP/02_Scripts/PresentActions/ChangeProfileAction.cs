using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.Unit;
using Cysharp.Threading.Tasks;
using DG.Tweening;

namespace _00_WorkFolder.PAP._02_Scripts.PresentActions
{
    public class ChangeProfileAction : PresentAction
    {
        private UnitView _unitView;
        private int _index;

        public ChangeProfileAction(UnitView unitView, int index)
        {
            _unitView = unitView;
            _index = index;
        }

        public override UniTask Play(SequenceManager sequence)
        {
            _unitView.ChangeCharacter(_index);
            return UniTask.CompletedTask;
        }
    }
}
