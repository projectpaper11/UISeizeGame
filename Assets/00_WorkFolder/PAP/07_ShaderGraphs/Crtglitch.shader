// URP Full Screen Pass Renderer Feature용 (Unity 2022.3+ / Unity 6)
// 켜기/끄기: Renderer Data의 Full Screen Pass Renderer Feature 체크박스 (코드에서는 CRTGlitchToggle.cs)
// 효과: 스캔라인 + RGB 분리 + 가로줄 지지직(라인 지터) + 가끔 네모 굴절(블록 UV 오프셋) + 노이즈 + 비네팅
Shader "Custom/CRTGlitch"
{
    Properties
    {
        _Intensity     ("Intensity",            Range(0, 1))    = 1
 
        [Header(Color)]
        _Chroma        ("RGB Split",            Range(0, 0.01)) = 0.002
        _Saturation    ("Saturation",           Range(0, 1))    = 0.75
        _Vignette      ("Vignette",             Range(0, 3))    = 1.2
        _Noise         ("Grain",                Range(0, 0.3))  = 0.05
 
        [Header(Scanline)]
        _ScanPixel     ("Scanline Pixel Size",  Float)          = 3
        _ScanStrength  ("Scanline Strength",    Range(0, 1))    = 0.3
 
        [Header(Glitch Timing)]
        _GlitchFPS     ("Glitch FPS (stepped)", Float)          = 15
 
        [Header(Line Jitter)]
        _LineCount     ("Line Bands",           Float)          = 80
        _LineChance    ("Line Chance",          Range(0, 1))    = 0.04
        _LineStrength  ("Line Offset",          Range(0, 0.05)) = 0.008
 
        [Header(Block Glitch)]
        _BlockGrid     ("Block Grid (x,y)",     Vector)         = (24, 14, 0, 0)
        _BlockBurst    ("Burst Chance / frame", Range(0, 1))    = 0.08
        _BlockChance   ("Block Chance in burst",Range(0, 0.1))  = 0.01
        _BlockOffset   ("Block UV Offset",      Range(0, 0.3))  = 0.06
    }
 
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" }
        ZWrite Off Cull Off ZTest Always
 
        Pass
        {
            Name "CRTGlitch"
 
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"
 
            float  _Chroma, _Saturation, _Vignette, _Noise;
            float  _ScanPixel, _ScanStrength;
            float  _GlitchFPS;
            float  _LineCount, _LineChance, _LineStrength;
            float4 _BlockGrid;
            float  _BlockBurst, _BlockChance, _BlockOffset;
            float  _Intensity;
 
            float Hash11(float p)
            {
                p = frac(p * 0.1031);
                p *= p + 33.33;
                p *= p + p;
                return frac(p);
            }
 
            float Hash21(float2 p)
            {
                float3 p3 = frac(p.xyx * 0.1031);
                p3 += dot(p3, p3.yzx + 33.33);
                return frac((p3.x + p3.y) * p3.z);
            }
 
            float3 Sample(float2 uv)
            {
                return SAMPLE_TEXTURE2D(_BlitTexture, sampler_LinearClamp, uv).rgb;
            }
 
            half4 Frag(Varyings input) : SV_Target
            {
                float2 screenUV = input.texcoord;      // 스캔라인/비네팅은 원본 좌표 기준
                float2 uv = screenUV;
 
                float k = saturate(_Intensity);
                if (k <= 0.0) return SAMPLE_TEXTURE2D(_BlitTexture, sampler_LinearClamp, screenUV); // 꺼짐: 원본 그대로
 
                // 시간을 계단식으로 끊어야 '지지직' 느낌이 남 (부드럽게 흐르면 물결처럼 보임)
                float t = floor(_Time.y * _GlitchFPS);
 
                // ---- 1. 가로줄 지지직: 화면을 가로 띠로 나누고, 일부 띠만 x로 밀기 ----
                float band = floor(uv.y * _LineCount);
                if (Hash21(float2(band, t)) < _LineChance)
                {
                    uv.x += (Hash21(float2(band, t + 17.3)) - 0.5) * 2.0 * _LineStrength * k;
                }
 
                // ---- 2. 가끔 네모 굴절: 특정 프레임에만, 일부 셀의 UV를 다른 위치로 ----
                if (Hash11(t * 0.731) < _BlockBurst)
                {
                    // 그리드 2개(큰/작은)를 섞어서 크기 다양하게
                    float2 cellA = floor(screenUV * _BlockGrid.xy);
                    float2 cellB = floor(screenUV * _BlockGrid.xy * 2.5);
                    float  rA = Hash21(cellA + t * 13.1);
                    float  rB = Hash21(cellB + t * 7.7);
 
                    float2 cell = (rA < _BlockChance) ? cellA : cellB;
                    if (rA < _BlockChance || rB < _BlockChance * 0.2)
                    {
                        float2 off = float2(Hash21(cell + t), Hash21(cell - t)) - 0.5;
                        uv += off * 2.0 * _BlockOffset * k;
                    }
                }
 
                // ---- 3. RGB 분리 (색수차) ----
                float  chroma = _Chroma * k;
                float3 col;
                col.r = Sample(uv + float2(chroma, 0)).r;
                col.g = Sample(uv).g;
                col.b = Sample(uv - float2(chroma, 0)).b;
 
                // ---- 4. 채도 낮추기 ----
                float lum = dot(col, float3(0.299, 0.587, 0.114));
                col = lerp(lum.xxx, col, lerp(1.0, _Saturation, k));
 
                // ---- 5. 스캔라인 (픽셀 단위로 고정) ----
                float py   = screenUV.y * _ScreenParams.y / max(_ScanPixel, 1.0);
                float scan = sin(py * PI) * 0.5 + 0.5;
                col *= lerp(1.0, scan, _ScanStrength * k);
 
                // ---- 6. 그레인 ----
                float n = Hash21(screenUV * _ScreenParams.xy + frac(_Time.y * 7.0) * 1000.0);
                col += (n - 0.5) * _Noise * k;
 
                // ---- 7. 비네팅 ----
                float2 d = screenUV - 0.5;
                col *= saturate(1.0 - dot(d, d) * _Vignette * k);
 
                return half4(col, 1);
            }
            ENDHLSL
        }
    }
}