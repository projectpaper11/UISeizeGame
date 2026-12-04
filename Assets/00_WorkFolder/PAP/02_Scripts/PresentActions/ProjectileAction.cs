using _00_WorkFolder.PAP._02_Scripts.Effect;
using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using MoreMountains.Feedbacks;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.PresentActions
{
    public class ProjectileAction : PresentAction
    {
        private readonly Projectile _prefab;
        private Vector3 _startPosition;
        private Vector3 _position;
        private float _duration;
        private Ease _easeType;
        public ProjectileAction(Projectile prefab,  Vector3 startPosition, Vector3 position, float duration, Ease easeType)
        {
            _prefab = prefab;
            _startPosition = startPosition;
            _position = position;
            _duration = duration;
            _easeType = easeType;
        }
        public override async UniTask Play(SequenceManager sequence)
        {
            Projectile player = Object.Instantiate(_prefab,_startPosition,Quaternion.identity);
            await player.FireProjectile(_startPosition, _position, _duration, _easeType, sequence.GetNextSkillSound());
        }
    }
}
