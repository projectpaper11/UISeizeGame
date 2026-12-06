using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.Effect
{
    [DefaultExecutionOrder(10000)]
    internal sealed class MariaCameraImpact : MonoBehaviour
    {
        // 스킬 타격/연출에서 오는 카메라 튕김 전체 세기 배율
        private const float StrengthScale = 0.55f;

        private Vector2 push;
        private Vector3 restingPosition;
        private Vector3 appliedOffset;
        private float startedAt;
        private float duration;
        private float oscillations;

        internal static void Trigger(Vector2 direction, float seconds, float rebounds)
        {
            var camera = Camera.main;
            if (!camera) return;

            if (!camera.TryGetComponent<MariaCameraImpact>(out var impact))
                impact = camera.gameObject.AddComponent<MariaCameraImpact>();

            // Apply the first kick even if the effect starts after LateUpdate.
            Vector2 kick = direction * (StrengthScale * (camera.orthographic ? camera.orthographicSize / 7f : 1f));
            float now = Time.unscaledTime;
            // Several enemies can be hit in one frame. Keep the strongest kick from that impact.
            if (impact.duration > 0f && now - impact.startedAt < 0.055f &&
                impact.push.sqrMagnitude >= kick.sqrMagnitude)
                return;
            impact.push = kick;
            impact.startedAt = now;
            impact.duration = seconds;
            impact.oscillations = rebounds;
            impact.ApplyAt(impact.startedAt);
        }

        private void LateUpdate()
        {
            if (duration > 0f)
                ApplyAt(Time.unscaledTime);
        }

        private void ApplyAt(float now)
        {
            RemoveOffset();
            float progress = Mathf.Clamp01((now - startedAt) / duration);
            if (progress >= 1f)
            {
                duration = 0f;
                return;
            }

            float phase = progress * oscillations * (Mathf.PI * 2f);
            float decay = (1f - progress) * (1f - progress);
            var across = new Vector2(-push.y, push.x);
            appliedOffset = (push * Mathf.Cos(phase) + across * (0.28f * Mathf.Sin(phase))) * decay;
            restingPosition = transform.localPosition;
            transform.localPosition = restingPosition + appliedOffset;
        }

        private void RemoveOffset()
        {
            if (transform.localPosition == restingPosition + appliedOffset)
                transform.localPosition = restingPosition;

            appliedOffset = Vector3.zero;
        }

        private void OnDisable()
        {
            RemoveOffset();
            duration = 0f;
        }
    }
}
