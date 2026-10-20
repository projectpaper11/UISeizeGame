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
        private float _speed;
        
        public ReturnMoveAction(UnitView view, Vector3 position, float speed)
        {
            _unitView = view;
            _position = position;
            _speed = speed;
        }
        public override async UniTask Play(SequenceManager sequence)
        {
            await _unitView.Return(_position, _speed);
        }
    }
}