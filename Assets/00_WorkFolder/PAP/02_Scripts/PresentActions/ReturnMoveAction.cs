using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.Unit;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.PresentActions
{
    public class ReturnMoveAction : PresentAction
    {
        private UnitView _unitView;
        private Vector3 _position;
        
        public ReturnMoveAction(UnitView view, Vector3 position)
        {
            _unitView = view;
            _position = position;
        }
        public override async UniTask Play(SequenceManager sequence)
        {
            await _unitView.Return(_position);
        }
    }
}