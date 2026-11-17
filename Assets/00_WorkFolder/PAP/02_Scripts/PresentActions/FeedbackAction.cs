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
        private readonly Transform _transform;
        private readonly Transform _directionSource;
        private readonly bool _useTransform;
        private readonly float _destroyDelay;
        public FeedbackAction(MMF_Player prefab, Vector3 position, Quaternion rotation)
        {
            _prefab = prefab;
            _position = position;
            _rotation = rotation;
        }

        public FeedbackAction(MMF_Player prefab, Transform transform, Quaternion rotation, float destroyDelay = 0f, Transform directionSource = null)
        {
            _prefab = prefab;
            _transform = transform;
            _directionSource = directionSource;
            _useTransform = true;
            _rotation = rotation;
            _destroyDelay = destroyDelay;
        }
        public override UniTask Play(SequenceManager sequence)
        {
            if (!_prefab || (_useTransform && !_transform))
                return UniTask.CompletedTask;

            Vector3 position = _useTransform ? _transform.position : _position;
            Quaternion rotation = _rotation;
            if (_directionSource)
            {
                Vector2 direction = position - _directionSource.position;
                if (direction.sqrMagnitude > 0.0001f)
                    rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f);
            }

            MMF_Player player = Object.Instantiate(_prefab, position, rotation);
            player.PlayFeedbacks();
            if (_destroyDelay > 0f)
                Object.Destroy(player.gameObject, _destroyDelay);
            return UniTask.CompletedTask;
        }
    }
}