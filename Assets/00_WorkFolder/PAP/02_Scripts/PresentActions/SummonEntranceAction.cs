using System;
using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.PresentActions
{
    public sealed class SummonEntranceAction : PresentAction
    {
        private const float DropFraction = 0.70f;

        private readonly GameObject _profile;
        private readonly Transform _mount;
        private readonly float _delay;
        private readonly float _duration;
        private readonly float _height;
        private readonly FeedbackAction _arrivalFeedback;

        public SummonEntranceAction(GameObject profile, Transform mount, float delay, float duration, float height,
            FeedbackAction arrivalFeedback = null)
        {
            _profile = profile;
            _mount = mount;
            _delay = delay;
            _duration = duration;
            _height = height;
            _arrivalFeedback = arrivalFeedback;
            _profile.SetActive(false);
        }

        public override async UniTask Play(SequenceManager sequence)
        {
            if (_delay > 0f)
                await UniTask.Delay(TimeSpan.FromSeconds(_delay));
            if (!_profile || !_mount)
                return;

            Vector3 origin = _mount.localPosition;
            Quaternion rotation = _mount.localRotation;
            float drop = _duration * DropFraction;
            float settle = _duration - drop;
            _mount.SetLocalPositionAndRotation(origin + Vector3.up * _height,
                rotation * Quaternion.Euler(0f, 0f, -9f));
            _arrivalFeedback?.GetEarlySkillSound()?.Invoke();
            _profile.SetActive(true);

            try
            {
                Sequence movement = DOTween.Sequence().SetLink(_mount.gameObject);
                movement.Append(_mount.DOLocalMove(origin + Vector3.down * (_height * 0.09f), drop)
                    .SetEase(Ease.InQuad)).ToUniTask().Forget();
                movement.Join(_mount.DOLocalRotateQuaternion(rotation * Quaternion.Euler(0f, 0f, 3f), drop)
                    .SetEase(Ease.OutQuad)).ToUniTask().Forget();
                movement.Append(_mount.DOLocalMove(origin, settle).SetEase(Ease.OutSine)).ToUniTask().Forget();
                movement.Join(_mount.DOLocalRotateQuaternion(rotation, settle).SetEase(Ease.OutSine)).ToUniTask().Forget();
                await movement.ToUniTask();
            }
            finally
            {
                if (_mount)
                    _mount.SetLocalPositionAndRotation(origin, rotation);
            }
        }
    }
}
