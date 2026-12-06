using System.Timers;
using Cysharp.Threading.Tasks;
using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using DG.Tweening;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.Effect
{
    public class Projectile : MonoBehaviour
    {
        public virtual async UniTask FireProjectile(Vector3 startPosition,Vector3 position, float duration, Ease easeType,
            TweenCallback playSound = null)
        {
            transform.position = startPosition;
            Vector2 dir = (position - transform.position).normalized;
            transform.rotation = Quaternion.Euler(new Vector3(0,0,Mathf.Atan2(dir.y,dir.x) * Mathf.Rad2Deg -90 ));
            Tween motion = transform.DOMove(position, duration).SetEase(easeType);
            await SequenceManager.WithSkillSoundLead(motion, playSound).ToUniTask();
            Destroy(gameObject);
        }
    }
}
