using MoreMountains.Feedbacks;

namespace _00_WorkFolder.PAP._02_Scripts.Effect
{
    // 이펙트 프리팹들의 MMF 카메라 흔들림을 한 곳에서 일괄로 줄인다 (각 프리팹 값은 그대로 두고 받는 쪽에서 배율 적용)
    public class DampedCameraShaker : MMCameraShaker
    {
        private const float ShakeScale = 0.5f;

        public override void ShakeCamera(float duration, float amplitude, float frequency,
            float amplitudeX, float amplitudeY, float amplitudeZ, bool useUnscaledTime) =>
            base.ShakeCamera(duration, amplitude * ShakeScale, frequency,
                amplitudeX * ShakeScale, amplitudeY * ShakeScale, amplitudeZ * ShakeScale, useUnscaledTime);
    }
}
