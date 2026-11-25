using System;
using MoreMountains.Feedbacks;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.Effect.Shockwave
{
    /// <summary>
    /// MMF_Player 에 추가해서 쓰는 도넛형 화면 굴절 파동. (Add Feedback > Camera > Shockwave Ring)
    /// 위치: Origin 을 넣으면 그 위치, 아니면 PlayFeedbacks(position) 으로 받은 위치, 그것도 없으면 플레이어 위치.
    /// </summary>
    [AddComponentMenu("")]
    [FeedbackHelp("화면을 도넛(링) 모양으로 굴절시키는 충격파를 재생합니다. Renderer2D 의 ShockwaveRing 렌더 피처가 켜져 있어야 보입니다.")]
    [FeedbackPath("Camera/Shockwave Ring")]
    [Serializable]
    public class MMF_ShockwaveRing : MMF_Feedback
    {
        public static bool FeedbackTypeAuthorized = true;

#if UNITY_EDITOR
        public override Color FeedbackColor => MMFeedbacksInspectorColors.CameraColor;
#endif

        public override float FeedbackDuration
        {
            get => ApplyTimeMultiplier(Settings.duration);
            set => Settings.duration = value;
        }

        [MMFInspectorGroup("Shockwave", true, 37)]
        [Tooltip("파동 중심. 비우면 재생 위치(PlayFeedbacks(position)) 사용")]
        public Transform Origin;
        [Tooltip("체크하면 위치 무시하고 화면 정중앙에서 재생")]
        public bool ScreenCenter;
        public ShockwaveSettings Settings = new();

        protected override void CustomPlayFeedback(Vector3 position, float feedbacksIntensity = 1.0f)
        {
            if (!Active || !FeedbackTypeAuthorized)
                return;

            float intensity = ComputeIntensity(feedbacksIntensity, position);

            if (ScreenCenter)
            {
                ShockwaveRing.PlayViewport(new Vector2(0.5f, 0.5f), Settings, intensity);
                return;
            }

            Vector3 world = Origin != null ? Origin.position : position;
            ShockwaveRing.Play(world, Settings, intensity);
        }

        protected override void CustomStopFeedback(Vector3 position, float feedbacksIntensity = 1.0f)
        {
            if (!Active || !FeedbackTypeAuthorized)
                return;
            ShockwaveRing.StopAll();
        }
    }
}
