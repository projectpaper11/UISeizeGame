Shader "UISeize/ShadowSlashSweep"
{
    Properties
    {
        _Radius ("Swing Radius", Range(0.1, 0.95)) = 0.755
        _Width ("Ink Width", Range(0.01, 0.35)) = 0.23
        _DrawAge ("Draw Time Fraction", Range(0.15, 0.8)) = 0.5
        _FadeAge ("Stroke Fade Fraction", Range(0.08, 0.5)) = 0.40
        _Opacity ("Opacity", Range(0, 1)) = 1
        _TipBoost ("Tip Light", Range(0, 1)) = 0.32
        _InkColor ("Shadow Body", Color) = (0.006, 0.004, 0.008, 1)
        _CharcoalColor ("Charcoal Shadow", Color) = (0.093, 0.079, 0.114, 1)
        [HDR] _EdgeColor ("Moving Glint", Color) = (0.43, 0.38, 0.50, 1)
    }

    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" }
        Blend SrcAlpha OneMinusSrcAlpha
        Cull Off
        ZWrite Off

        Pass
        {
            Tags { "LightMode"="SRPDefaultUnlit" }

            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float _Radius, _Width, _DrawAge, _FadeAge, _Opacity, _TipBoost;
                half4 _InkColor, _CharcoalColor, _EdgeColor;
            CBUFFER_END

            struct Attributes
            {
                float3 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                half4 color : COLOR;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                half2 timing : TEXCOORD1;
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS);
                output.uv = input.uv;
                // Color over Lifetime supplies normalized age without color-space conversion.
                output.timing = input.color.ra;
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                const float startAngle = -102.0;
                const float endAngle = 124.0;
                float2 p = input.uv * 2.0 - 1.0;
                float angle = atan2(p.x, p.y + 0.00001);
                float path = (degrees(angle) - startAngle) / (endAngle - startAngle);
                float reach = _Radius + 0.035 * sin(angle) - 0.042 * (1.0 - cos(angle));

                // A point on the stroke wakes up when the blade passes it.
                // Immediately after the swing, earlier points are already dissipating.
                float localAge = input.timing.x - path * _DrawAge;
                float write = smoothstep(0.0, 0.019, localAge);
                float dissolve = smoothstep(_FadeAge * 0.26, _FadeAge, localAge);
                float taperIn = smoothstep(0.0, 0.15, path);
                float taperOut = 1.0 - smoothstep(0.84, 1.0, path);
                float ends = taperIn * taperOut;
                float opacity = write * ends * (1.0 - dissolve);

                float mature = smoothstep(0.005, 0.056, localAge);
                float grain = 0.005 * sin(angle * 24.0 + 0.7) + 0.0025 * sin(angle * 51.0 - 0.5);
                float outer = reach + grain * mature;
                float width = _Width * lerp(0.18, 1.0, mature)
                    * lerp(1.0, 0.36, dissolve) * lerp(0.14, 1.0, ends);
                float inner = outer - width;
                float distance = length(p);
                float aa = clamp(fwidth(distance), 0.003, 0.018);
                float silhouette = smoothstep(inner - aa * 1.25, inner + aa, distance)
                    * (1.0 - smoothstep(outer - aa, outer + aa, distance));
                float crossSection = saturate((distance - inner) / max(width, 0.001));
                float charcoal = smoothstep(0.61, 0.97, crossSection);
                half3 shadow = lerp(_InkColor.rgb, _CharcoalColor.rgb, charcoal * 0.80);
                float shadowAlpha = opacity * silhouette;

                // A lighter filament follows behind the stroke and breaks into brush fibers.
                float fiberR = inner - 0.021 - grain * 1.7;
                float fiberMask = 1.0 - smoothstep(0.004, 0.017 + aa, abs(distance - fiberR));
                float gaps = smoothstep(-0.34, 0.30, sin(angle * 16.0 + 0.9) + 0.30 * sin(angle * 37.0));
                float fiber = opacity * fiberMask * gaps * mature * 0.58;
                float head = 1.0 - smoothstep(0.008, 0.037, abs(localAge - 0.005));
                float glintMask = 1.0 - smoothstep(0.004, 0.028 + aa, abs(distance - reach + 0.004));
                float glint = head * glintMask * ends * _TipBoost;

                float accentAlpha = max(fiber, glint);
                half3 accent = lerp(_CharcoalColor.rgb, _EdgeColor.rgb, saturate(glint * 2.3));
                float inkAlpha = shadowAlpha * (1.0 - accentAlpha);
                float alpha = inkAlpha + accentAlpha;
                half3 color = (shadow * inkAlpha + accent * accentAlpha) / max(alpha, 0.0001);
                return half4(color, alpha * _Opacity * input.timing.y);
            }
            ENDHLSL
        }
    }
}
