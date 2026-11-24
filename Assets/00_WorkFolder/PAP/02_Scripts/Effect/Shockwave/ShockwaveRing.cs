using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace _00_WorkFolder.PAP._02_Scripts.Effect.Shockwave
{
    [Serializable]
    public class ShockwaveSettings
    {
        [Tooltip("퍼지는 데 걸리는 시간(초)")]
        public float duration = 0.6f;

        [Header("크기 (화면 높이 = 1)")]
        public float startRadius = 0f;
        public float endRadius = 0.6f;
        [Tooltip("링(도넛) 두께")]
        public float thickness = 0.08f;
        [Tooltip("끝날 때 두께 배율 (1 = 그대로, 2 = 퍼지면서 두 배로 두꺼워짐)")]
        public float thicknessAtEnd = 1.6f;

        [Header("굴절")]
        [Tooltip("화면이 휘는 세기 (0.02 ~ 0.06 정도가 적당)")]
        public float strength = 0.04f;
        [Tooltip("RGB 분리 (0 ~ 1)")]
        [Range(0f, 1f)] public float chroma = 0.35f;
        [Tooltip("링 테두리 밝기 (0이면 순수 굴절만)")]
        [Range(0f, 1f)] public float rimBrightness = 0.08f;

        [Header("곡선 (0~1 진행도)")]
        public AnimationCurve radiusCurve = new(new Keyframe(0f, 0f, 0f, 2.5f), new Keyframe(1f, 1f, 0f, 0f));
        public AnimationCurve strengthCurve = new(new Keyframe(0f, 1f), new Keyframe(0.6f, 0.7f), new Keyframe(1f, 0f));

        [Tooltip("체크하면 Time.timeScale(히트스톱 등)의 영향을 받지 않음")]
        public bool unscaledTime = true;

        public ShockwaveSettings Clone() => (ShockwaveSettings)MemberwiseClone();
    }

    /// <summary>
    /// 도넛형 화면 굴절 파동 재생기. 씬에 없어도 Play 호출 시 자동으로 생성된다.
    /// 화면 효과는 Renderer2D 의 Full Screen Pass Renderer Feature "ShockwaveRing" (Mat_ShockwaveRing, ShockwaveRingGraph) 이 그린다.
    /// 피처는 파동이 재생 중일 때만 켜진다.
    /// </summary>
    public class ShockwaveRing : MonoBehaviour
    {
        private const int MaxWaves = 8;

        private static readonly int CountId = Shader.PropertyToID("_ShockwaveCount");
        private static readonly int DataAId = Shader.PropertyToID("_ShockwaveA");
        private static readonly int DataBId = Shader.PropertyToID("_ShockwaveB");

        private static ShockwaveRing _instance;

        [Tooltip("비워두면 Camera.main")]
        [SerializeField] private Camera targetCamera;
        [Tooltip("파동이 있을 때만 켜는 렌더 피처. 비워두면 이름이 'ShockwaveRing' 인 피처를 자동으로 찾음")]
        [SerializeField] private ScriptableRendererFeature feature;
        [SerializeField] private ShockwaveSettings defaultSettings = new();

        private readonly List<Wave> _waves = new();
        private readonly Vector4[] _dataA = new Vector4[MaxWaves];
        private readonly Vector4[] _dataB = new Vector4[MaxWaves];

        private class Wave
        {
            public ShockwaveSettings Settings;
            public bool FollowWorld;
            public Vector3 World;
            public Vector2 Viewport;
            public float Elapsed;
            public float Intensity;
        }

        public static ShockwaveRing Instance
        {
            get
            {
                if (_instance == null)
                    _instance = new GameObject("[ShockwaveRing]").AddComponent<ShockwaveRing>();
                return _instance;
            }
        }

        public ShockwaveSettings DefaultSettings => defaultSettings;

        /// <summary>월드 좌표에서 파동 시작. 카메라가 흔들려도 그 위치를 따라간다.</summary>
        public static void Play(Vector3 worldPosition, ShockwaveSettings settings = null, float intensity = 1f) =>
            Instance.Add(new Wave { FollowWorld = true, World = worldPosition }, settings, intensity);

        /// <summary>화면 좌표(0~1 viewport)에서 파동 시작.</summary>
        public static void PlayViewport(Vector2 viewport, ShockwaveSettings settings = null, float intensity = 1f) =>
            Instance.Add(new Wave { FollowWorld = false, Viewport = viewport }, settings, intensity);

        public static void StopAll()
        {
            if (_instance == null) return;
            _instance._waves.Clear();
            _instance.Push();
        }

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }
            _instance = this;
            Shader.SetGlobalInt(CountId, 0);
        }

        private void OnDisable()
        {
            _waves.Clear();
            Shader.SetGlobalInt(CountId, 0);
            SetFeature(false);
        }

        private void OnDestroy()
        {
            if (_instance == this) _instance = null;
        }

        private void Add(Wave wave, ShockwaveSettings settings, float intensity)
        {
            wave.Settings = (settings ?? defaultSettings).Clone();
            wave.Intensity = intensity;
            if (_waves.Count >= MaxWaves)
                _waves.RemoveAt(0); // 가장 오래된 파동부터 밀어냄
            _waves.Add(wave);
            SetFeature(true);
        }

        private void LateUpdate()
        {
            if (_waves.Count == 0) return;

            for (int i = _waves.Count - 1; i >= 0; i--)
            {
                Wave w = _waves[i];
                w.Elapsed += w.Settings.unscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;
                if (w.Elapsed >= Mathf.Max(0.01f, w.Settings.duration))
                    _waves.RemoveAt(i);
            }

            Push();
            if (_waves.Count == 0)
                SetFeature(false);
        }

        private void Push()
        {
            Camera cam = targetCamera ? targetCamera : Camera.main;
            int count = 0;
            foreach (Wave w in _waves)
            {
                ShockwaveSettings s = w.Settings;
                float t = Mathf.Clamp01(w.Elapsed / Mathf.Max(0.01f, s.duration));
                float grow = s.radiusCurve.Evaluate(t);

                Vector2 center = w.Viewport;
                if (w.FollowWorld)
                {
                    if (!cam) continue;
                    Vector3 vp = cam.WorldToViewportPoint(w.World);
                    if (vp.z < 0f) continue;
                    center = vp;
                }

                float radius = Mathf.LerpUnclamped(s.startRadius, s.endRadius, grow);
                float thickness = s.thickness * Mathf.LerpUnclamped(1f, s.thicknessAtEnd, grow);
                float strength = s.strength * s.strengthCurve.Evaluate(t) * w.Intensity;

                _dataA[count] = new Vector4(center.x, center.y, radius, strength);
                _dataB[count] = new Vector4(thickness, s.chroma, s.rimBrightness, 0f);
                count++;
            }

            for (int i = count; i < MaxWaves; i++)
            {
                _dataA[i] = Vector4.zero;
                _dataB[i] = Vector4.zero;
            }

            Shader.SetGlobalVectorArray(DataAId, _dataA);
            Shader.SetGlobalVectorArray(DataBId, _dataB);
            Shader.SetGlobalInt(CountId, count);
        }

        private void SetFeature(bool active)
        {
            if (feature == null)
                feature = FindFeature();
            if (feature != null && feature.isActive != active)
                feature.SetActive(active);
        }

        // 인스펙터에 안 넣었으면 현재 파이프라인의 렌더러 데이터에서 이름으로 찾는다.
        private const string FeatureName = "ShockwaveRing";
        private bool _searchedFeature;

        private ScriptableRendererFeature FindFeature()
        {
            if (_searchedFeature) return null;
            _searchedFeature = true;

            if (UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline is not UniversalRenderPipelineAsset urp)
                return null;
            foreach (ScriptableRendererData data in urp.rendererDataList)
            {
                if (data == null) continue;
                foreach (ScriptableRendererFeature f in data.rendererFeatures)
                    if (f != null && f.name == FeatureName)
                        return f;
            }

            Debug.LogWarning($"[ShockwaveRing] 렌더러에 '{FeatureName}' Full Screen Pass 피처가 없습니다.");
            return null;
        }

        [ContextMenu("Test: 화면 중앙 파동")]
        private void TestCenter() => PlayViewport(new Vector2(0.5f, 0.5f));
    }
}
