using DG.Tweening;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.Tutorials
{
    public class TutorialPointer : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private CanvasGroup group;

        public void MoveTargetPosition(Vector3 worldPosition)
        {
            target.DOMove(Camera.main.WorldToScreenPoint(worldPosition), 0.5f);
        }

        public void ScalingTarget(Vector3 scale)
        {
            target.DOScale(scale, 0.5f);
        }

        public void FadeTarget(bool isFade)
        {
            group.blocksRaycasts = false;
            group.DOFade(isFade ? 0f : 1f, 0.25f);
        }
    }
}
