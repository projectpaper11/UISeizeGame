using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.Unit;
using Cysharp.Threading.Tasks;
using DG.Tweening;

namespace _00_WorkFolder.PAP._02_Scripts.PresentActions
{
    public class ScaleAction : PresentAction
    {
        private UnitView _unitView;
        private float _scale;
        private float _duration;
        private Ease _ease;
        private bool _timeTrack;

        public ScaleAction(UnitView unitView, float scale, float duration, Ease ease, bool timeTrack)
        {
            _unitView = unitView;
            _scale = scale;
            _duration = duration;
            _ease = ease;
            _timeTrack = timeTrack;
        }

        public override async UniTask Play(SequenceManager sequence)
        {
            if (_timeTrack)
                await _unitView.ScaleTo(_scale, _duration, _ease);
            else
                _unitView.ScaleTo(_scale, _duration, _ease).Forget();
        }
    }
}
