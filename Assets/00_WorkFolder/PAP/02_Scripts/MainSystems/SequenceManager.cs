using System;
using System.Collections.Generic;
using _00_WorkFolder.PAP._02_Scripts.PresentActions;
using _00_WorkFolder.PAP._02_Scripts.Unit;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.MainSystems
{
    public class SequenceManager : MonoBehaviour
    {
        public static SequenceManager Instance { get; private set; }
        public bool IsPlaying { get; private set; }
        internal bool HasPendingActions => _actions.Count > 0;
        internal const float SkillSoundLead = .23f;

        public Dictionary<Unit.Unit, UnitView> UnitViews { get; private set; } = new Dictionary<Unit.Unit, UnitView>();
        public Dictionary<Unit.Unit, Vector3> UnitPositions { get; private set; } = new Dictionary<Unit.Unit, Vector3>();

        public event Action OnPlayStart;
        public event Action OnPlayEnd;
        private List<PresentAction> _actions = new List<PresentAction>();

        private void Awake() => Instance = this;

        public void RegisterUnit(Unit.Unit unit, UnitView view)
        {
            UnitViews.Add(unit, view);
            UnitPositions.Add(unit, view.transform.position);
        }

        public void UnregisterUnit(Unit.Unit unit)
        {
            UnitViews.Remove(unit);
            UnitPositions.Remove(unit);
        }

        public SequenceManager Append(PresentAction action)
        {
            if (action == null) return this;
            _actions.Add(action);
            return this;
        }

        public SequenceManager AppendInterval(float interval)
        {
            WaitAction action = new WaitAction(interval);
            _actions.Add(action);
            return this;
        }
        
        public void Clear() => _actions.Clear();

        internal TweenCallback GetNextSkillSound()
        {
            if (_actions.Count == 0 || _actions[0] is not FeedbackAction feedback)
                return null;

            var playSound = feedback.GetEarlySkillSound();
            if (playSound == null)
                return null;

            return () =>
            {
                if (this && _actions.Count > 0 && _actions[0] == feedback)
                    playSound();
            };
        }

        internal static Tween WithSkillSoundLead(Tween motion, TweenCallback playSound)
        {
            float duration = motion.Duration(false);
            if (playSound == null || duration <= SkillSoundLead)
                return motion;

            return DOTween.Sequence().Append(motion).InsertCallback(duration - SkillSoundLead, playSound);
        }

        public async UniTask Play()
        {
            if (IsPlaying) return;
            IsPlaying = true;
            
            OnPlayStart?.Invoke();
            try
            {
                while (_actions.Count > 0)
                {
                    PresentAction action = _actions[0];
                    _actions.RemoveAt(0);
                    try
                    {
                        await action.Play(this);
                    }
                    catch (Exception e)
                    {
                        Debug.LogException(e);
                    }
                }
            }
            finally
            {
                IsPlaying = false;
                OnPlayEnd?.Invoke();
                Clear();
            }
        }
    }
}
