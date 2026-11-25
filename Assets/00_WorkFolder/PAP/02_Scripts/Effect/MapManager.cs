using DG.Tweening;
using MoreMountains.Feedbacks;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.Effect
{
    public class MapManager : MonoBehaviour
    {
        public static MapManager Instance;
        [SerializeField] private SpriteRenderer upperBackground;
        [SerializeField] private SpriteRenderer lowerBackground;
        [SerializeField] private MMF_Player openPlayer;

        private void Awake() => Instance = this;

        public void EffectOpenBackground()
        {

            openPlayer.PlayFeedbacks();
            upperBackground.transform.DOMoveY(10, 1f).SetEase(Ease.InSine);
            lowerBackground.transform.DOMoveY(-10, 1f).SetEase(Ease.InSine);
        }
    }
}
