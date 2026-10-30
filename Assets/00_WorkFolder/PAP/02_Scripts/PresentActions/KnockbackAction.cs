using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.Unit;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.PresentActions
{
    public class KnockbackAction : PresentAction
    {
        private UnitView _unitView;
        private Vector3 _position;
        private Vector3 _returnPosition;
        private float _speed;
        public KnockbackAction(UnitView unitView, Vector3 position, Vector3 returnPosition, float speed)
        {
            _unitView = unitView;
            _position = position;
            _returnPosition = returnPosition;
            _speed = speed;
        }
        public override UniTask Play(SequenceManager sequence)
        {
            _unitView.Knockback(_position,_speed).ContinueWith(
                () => _unitView.KnockbackReturn(_returnPosition,_speed)).Forget();
            return UniTask.CompletedTask;
        }
    }
}