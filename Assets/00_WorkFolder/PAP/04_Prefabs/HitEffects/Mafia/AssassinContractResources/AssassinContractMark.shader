Shader "UISeize/AssassinContractMark"
{
    Properties
    {
        [Enum(Seal,0,Fleck,1)] _Mode ("Layer", Float) = 0
        _Opacity ("Opacity", Range(0, 1)) = 1
        _Ink ("Ink", Color) = (0.10, 0.025, 0.04, 1)
        _Wax ("Wax", Color) = (0.57, 0.14, 0.20, 1)
        [HDR] _Ivory ("Ivory", Color) = (1.17, 0.99, 0.89, 1)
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
                float _Mode, _Opacity;
                half4 _Ink, _Wax, _Ivory;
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
                // Red carries the particle's linear age.
                output.timing = input.color.ra;
                return output;
            }

            float BoxDistance(float2 p, float2 halfSize)
            {
                return max(abs(p.x) - halfSize.x, abs(p.y) - halfSize.y);
            }

            float Dagger(float2 p, float aa)
            {
                float bladeWidth = 0.107 * saturate((p.y + 0.36) / 0.24);
                float blade = max(abs(p.x - p.y * 0.033) - bladeWidth,
                    max(-0.365 - p.y, p.y - 0.104));
                float guard = BoxDistance(float2(p.x, p.y - 0.09 + 0.36 * abs(p.x)), float2(0.19, 0.035));
                float grip = BoxDistance(p - float2(0.0, 0.177), float2(0.041, 0.091));
                float pommel = abs(p.x) + abs(p.y - 0.286) - 0.073;
                return 1.0 - smoothstep(0.0, aa, min(min(blade, guard), min(grip, pommel)));
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float2 p = input.uv * 2.0 - 1.0;
                float age = saturate(input.timing.x);
                float aa = clamp(fwidth(p.x) * 0.76, 0.005, 0.032);
                float alpha;
                half3 color;

                if (_Mode < 0.5)
                {
                    float drop = smoothstep(0.0, 0.14, age);
                    float press = smoothstep(0.088, 0.14, age) * (1.0 - smoothstep(0.14, 0.25, age));
                    float scale = lerp(1.40, 1.0, drop);
                    float2 q = (p - float2(0.0, 0.23 * (1.0 - drop))) / scale;
                    q *= float2(1.0 - press * 0.07, 1.0 + press * 0.19);
                    q = float2(q.x * 0.993 + q.y * 0.118, q.y * 0.993 - q.x * 0.118);

                    float radius = length(q);
                    float theta = atan2(q.y, q.x + 0.00001);
                    float rough = 0.025 * sin(theta * 8.0 + 0.9)
                        + 0.021 * sin(theta * 13.0) + 0.015 * sin(theta * 21.0 + 0.3);
                    float outer = 0.58 + rough + 0.028 * sin(theta * 3.0);
                    float wax = 1.0 - smoothstep(outer, outer + aa, radius);
                    float stroke = 1.0 - smoothstep(0.01, 0.032 + aa,
                        abs(radius - (0.435 + rough * 0.35)));
                    stroke *= 0.62 + 0.38 * smoothstep(-0.64, 0.45, sin(theta * 5.0 + 0.9));

                    float stamp = Dagger(q, aa);
                    float bevel = saturate(0.55 + q.y * 0.73 - abs(q.x) * 0.91);
                    float edge = smoothstep(0.48, outer - 0.012, radius);
                    half3 waxColor = lerp(_Ink.rgb, _Wax.rgb, bevel * (1.0 - edge * 0.76));
                    waxColor = lerp(waxColor, _Wax.rgb, stroke * 0.63);
                    half3 steel = lerp(_Ivory.rgb * 0.54, _Ivory.rgb, smoothstep(-0.027, 0.026, q.x));
                    waxColor = lerp(waxColor, steel, stamp);
                    waxColor += _Ivory.rgb * (press * (stroke * 0.28 + stamp * 0.17));
                    float sealAlpha = wax * smoothstep(0.0, 0.10, age);

                    float wave = smoothstep(0.12, 0.54, age);
                    float ripple = 1.0 - smoothstep(0.015, 0.043 + aa,
                        abs(length(p) - lerp(0.48, 0.96, wave)));
                    ripple *= smoothstep(0.08, 0.16, age) * (1.0 - wave)
                        * (0.27 + 0.73 * smoothstep(-0.62, 0.9, sin(5.0 * theta)));
                    float ringAlpha = ripple * 0.64 * (1.0 - sealAlpha);
                    float total = sealAlpha + ringAlpha;
                    color = lerp(_Wax.rgb, waxColor, sealAlpha / max(total, 0.001));
                    alpha = total * (1.0 - smoothstep(0.57, 0.99, age));
                }
                else
                {
                    float width = 0.29 * saturate(1.0 - abs(p.y));
                    float mark = 1.0 - smoothstep(width, width + aa, abs(p.x + p.y * 0.23));
                    alpha = mark * smoothstep(0.0, 0.08, age) * (1.0 - smoothstep(0.10, 0.95, age));
                    color = lerp(_Wax.rgb, _Ivory.rgb, saturate(0.70 - p.y * 0.32 - age));
                }

                return half4(color, alpha * _Opacity * input.timing.y);
            }
            ENDHLSL
        }
    }
}
