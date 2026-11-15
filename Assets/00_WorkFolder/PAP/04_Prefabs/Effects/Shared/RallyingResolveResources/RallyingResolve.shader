Shader "UISeize/RallyingResolve"
{
    Properties
    {
        [Enum(Rise,0,Pulse,1,Ember,2)] _Mode ("Layer", Float) = 0
        _Opacity ("Opacity", Range(0, 1)) = 1.0
        _InkColor ("Ink", Color) = (0.21, 0.015, 0.034, 1)
        _Crimson ("Crimson", Color) = (0.74, 0.071, 0.125, 1)
        [HDR] _Glint ("Glint", Color) = (1.54, 0.97, 0.66, 1)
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
                half4 _InkColor, _Crimson, _Glint;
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
                // Red carries normalized age. Alpha is independent of that gradient.
                output.timing = input.color.ra;
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float2 p = input.uv * 2.0 - 1.0;
                float age = saturate(input.timing.x);
                float fade = 1.0 - smoothstep(0.43, 1.0, age);
                float alpha;
                half3 color;

                if (_Mode < 0.5)
                {
                    float y = saturate(input.uv.y);
                    float right = step(0.0, p.x);
                    float head = lerp(-0.06, 1.05, smoothstep(0.0, 0.68, age));
                    float lag = head - y - right * 0.09;
                    float rise = smoothstep(-0.021, 0.046, lag)
                        * (1.0 - smoothstep(0.44, 0.79, lag));
                    float tip = smoothstep(-0.013, 0.040, lag)
                        * (1.0 - smoothstep(0.09, 0.22, lag));
                    float reach = lerp(0.19, 0.67, y)
                        + lerp(-0.06, 0.05, right) * sin(y * 3.14159)
                        + 0.046 * sin(y * 12.5 + right * 1.6);
                    float width = lerp(0.142, 0.030, y) * lerp(1.0, 0.38, tip);
                    float cut = abs(p.x) - reach;
                    float aa = clamp(fwidth(cut), 0.005, 0.025);
                    float ink = 1.0 - smoothstep(width * 0.80, width + aa, abs(cut));
                    float brightEdge = (1.0 - smoothstep(width * 0.33, width, abs(cut)))
                        * (0.65 + 0.35 * sin(y * 16.0 + right * 2.0));
                    float edgeDetail = 0.52 + 0.48 * smoothstep(-0.03, 0.1, cut);
                    color = lerp(_InkColor.rgb, _Crimson.rgb, brightEdge * edgeDetail);
                    color = lerp(color, _Glint.rgb, brightEdge * tip * 0.68);
                    alpha = ink * rise * smoothstep(0.04, 0.23, y) * (1.0 - smoothstep(0.81, 0.99, y)) * fade;
                }
                else if (_Mode < 1.5)
                {
                    // A small flaring highlight that sits between the two rising ribbons.
                    float2 ray = abs(p);
                    float opening = lerp(0.52, 1.0, smoothstep(0.0, 0.32, age));
                    float upright = 1.0 - smoothstep(0.08, 1.0, ray.x / 0.09 + ray.y / (0.73 * opening));
                    float cross = 1.0 - smoothstep(0.04, 1.0, ray.x / (0.73 * opening) + ray.y / 0.12);
                    float shine = max(upright, cross * 0.74);
                    float glow = exp2(-dot(p * float2(1.45, 1.90), p * float2(1.45, 1.90)) * 7.5);
                    color = lerp(_Crimson.rgb, _Glint.rgb, shine);
                    alpha = max(shine, 0.23 * glow) * smoothstep(0.0, 0.09, age) * fade;
                }
                else
                {
                    // Asymmetric angular particles keep the rising glints small and readable.
                    float crossSection = abs(p.x - 0.17 * p.y);
                    float taper = saturate(1.0 - abs(p.y));
                    float edge = crossSection - taper * 0.34;
                    float facet = 1.0 - smoothstep(-0.01, 0.04, edge);
                    color = lerp(_Crimson.rgb, _Glint.rgb, saturate(0.32 - p.y * 0.67));
                    alpha = facet * smoothstep(0.0, 0.16, taper) * fade;
                }

                return half4(color, alpha * _Opacity * input.timing.y);
            }
            ENDHLSL
        }
    }
}
