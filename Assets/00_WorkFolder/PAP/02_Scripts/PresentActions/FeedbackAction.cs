using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using Cysharp.Threading.Tasks;
using MoreMountains.Feedbacks;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.PresentActions
{
    public class FeedbackAction : PresentAction
    {
        private readonly MMF_Player _prefab;
        private Vector3 _position;
        private Quaternion _rotation;
        private Transform _transform;
        public FeedbackAction(MMF_Player prefab, Vector3 position, Quaternion rotation)
        {
            _prefab = prefab;
            _position = position;
            _rotation = rotation;
        }

        public FeedbackAction(MMF_Player prefab, Transform transform)
        {
            _prefab = prefab;
            _transform = transform;
        }
        public override UniTask Play(SequenceManager sequence)
        {
            MMF_Player player = null;
            if (_transform)
                player = Object.Instantiate(_prefab,_transform.position,_transform.rotation);
            else
                player = Object.Instantiate(_prefab,_position,_rotation);
            player.PlayFeedbacks();
            return UniTask.CompletedTask;
        }
    }
}