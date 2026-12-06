using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using MoreMountains.Feedbacks;
using Seize.Audio;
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
        private int _earlySoundIndex = -1;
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

        internal TweenCallback GetEarlySkillSound()
        {
            var audio = SeizeAudio.Instance;
            if (!audio || !_prefab || !_prefab.gameObject.activeSelf || !_prefab.CanPlay ||
                _prefab.OnlyPlayIfWithinRange || _prefab.InitialDelay != 0f ||
                _prefab.ChanceToPlay != 100f || _prefab.FeedbacksList == null)
                return null;

            int soundIndex = _prefab.FeedbacksList.FindIndex(feedback => feedback is MMF_Sound { Label: "Skill Audio" });
            if (soundIndex < 0)
                return null;

            var sound = (MMF_Sound)_prefab.FeedbacksList[soundIndex];
            if (!audio.CanPlaySkillSoundEarly(sound))
                return null;

            return () =>
            {
                if (_earlySoundIndex < 0 && (!_useTransform || _transform) && audio &&
                    audio.TryPlaySkillSoundEarly(sound))
                    _earlySoundIndex = soundIndex;
            };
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
            if (_earlySoundIndex >= 0)
                player.FeedbacksList[_earlySoundIndex].Active = false;
            player.PlayFeedbacks();
            if (_destroyDelay > 0f)
                Object.Destroy(player.gameObject, _destroyDelay);
            return UniTask.CompletedTask;
        }
    }
}
