using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using Cysharp.Threading.Tasks;
using MoreMountains.Feedbacks;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.PresentActions
{
    public class FeedbackConnectAction : PresentAction
    {
        private readonly MMF_Player _prefab;
        private Vector3 _position;
        private Transform _targetTrm;
        public FeedbackConnectAction(MMF_Player prefab, Vector3 position, Transform targetTrm)
        {
            _prefab = prefab;
            _position = position;
            _targetTrm = targetTrm;
        }

        public override UniTask Play(SequenceManager sequence)
        {
            Vector3 dir = _position - _targetTrm.position;
            dir.Normalize();
            MMF_Player player =  Object.Instantiate(_prefab,_position, 
                Quaternion.Euler(0,0,Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 90f));
            player.GetFeedbackOfType<MMF_DestinationTransform>().Destination = _targetTrm;
            player.PlayFeedbacks();
            return UniTask.CompletedTask;
        }
    }
}