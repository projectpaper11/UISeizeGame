Shader "UISeize/ControlDoll"
{
    Properties
    {
        [NoScaleOffset] _MainTex ("Marionette face", 2D) = "white" {}
        _Opacity ("Opacity", Range(0, 1)) = 1
        _Tint ("Tint", Color) = (0.68, 0.64, 0.64, 1)
        [HDR] _Accent ("Highlight", Color) = (1.3, 1.19, 1.08, 1)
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

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            CBUFFER_START(UnityPerMaterial)
                float _Opacity;
                half4 _Tint, _Accent;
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
                // The particle gradient supplies linear age in red and opacity in alpha.
                output.timing = input.color.ra;
                return output;
            }


            float Segment(float2 position, float2 from, float2 to)
            {
                float2 axis = to - from;
                float along = saturate(dot(position - from, axis) / max(dot(axis, axis), 0.00001));
                return length(position - from - axis * along);
            }

            float2 Rotate(float2 position, float angle)
            {
                float s = sin(angle);
                float c = cos(angle);
                return float2(position.x * c - position.y * s, position.x * s + position.y * c);
            }

            float Pulse(float age, float start, float peak, float stop)
            {
                return smoothstep(start, peak, age) * (1.0 - smoothstep(peak, stop, age));
            }

            float Cord(float2 p, float2 anchor, float2 hook, float slack, float width, float aa)
            {
                float2 knot = lerp(anchor, hook, 0.53) + float2(slack, 0.0);
                float dist = min(Segment(p, anchor, knot), Segment(p, knot, hook));
                return 1.0 - smoothstep(width, width + aa, dist);
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float2 p = (input.uv * 2.0 - 1.0) * float2(0.80, 1.0);
                float age = saturate(input.timing.x);
                float appear = smoothstep(0.05, 0.19, age);
                float left = Pulse(age, 0.17, 0.23, 0.33);
                float right = Pulse(age, 0.30, 0.37, 0.53);
                float retract = smoothstep(0.54, 0.90, age);
                float fade = 1.0 - smoothstep(0.52, 0.95, age);

                float2 center = float2(-0.15 * left + 0.14 * right,
                    lerp(0.26, -0.18, appear) + 0.092 * left + 0.12 * right + 0.38 * retract);
                float angle = lerp(-0.16, 0.035, appear) + 0.29 * left - 0.24 * right;
                float size = lerp(0.59, 0.99, appear) - retract * 0.38;
                float2 uv = 0.5 + Rotate(p - center, -angle) / size;
                half4 face = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, saturate(uv));
                float inBounds = step(0.0, uv.x) * step(0.0, uv.y) * step(uv.x, 1.0) * step(uv.y, 1.0);
                float faceAlpha = face.a * inBounds * appear;

                float lace = smoothstep(0.0, 0.16, age);
                float aa = clamp(fwidth(p.x) * 0.8, 0.003, 0.045);
                float2 hookL = center + Rotate(float2(-0.21, 0.33) * size, angle);
                float2 hookC = center + Rotate(float2(0.00, 0.42) * size, angle);
                float2 hookR = center + Rotate(float2(0.21, 0.32) * size, angle);
                hookL.y = lerp(1.02, hookL.y, lace);
                hookC.y = lerp(1.02, hookC.y, lace);
                hookR.y = lerp(1.02, hookR.y, lace);
                float slack = 0.037 * (1.0 - saturate(left + right));
                float cordA = Cord(p, float2(-0.49, 1.03), hookL, -slack, 0.008, aa);
                float cordB = Cord(p, float2(0.08, 1.03), hookC, slack, 0.006, aa);
                float cordC = Cord(p, float2(0.49, 1.03), hookR, slack * 1.4, 0.009, aa);
                float thread = max(cordA * 0.88, max(cordB * 0.57, cordC))
                    * (1.0 - smoothstep(0.81, 1.0, p.y)) * smoothstep(0.0, 0.075, age);

                // Flecks kick out from each side on the two sharp pulls.
                float2 pull = p - center;
                float glide = (1.0 - right) * 0.13;
                float fleckA = 1.0 - smoothstep(0.008, 0.022 + aa,
                    Segment(pull, float2(-0.52, -0.21), float2(-0.69, -0.30)));
                float fleckB = 1.0 - smoothstep(0.008, 0.022 + aa,
                    Segment(pull, float2(0.49 + glide, 0.19), float2(0.65 + glide, 0.31)));
                float fleckC = 1.0 - smoothstep(0.008, 0.018 + aa,
                    Segment(pull, float2(0.45 + glide, 0.02), float2(0.56 + glide, 0.04)));
                float snags = max(left * fleckA, right * max(fleckB, fleckC * 0.62));

                float behind = max(thread, snags);
                float matte = faceAlpha + behind * (1.0 - faceAlpha);
                half3 cordColor = lerp(_Tint.rgb, _Accent.rgb, saturate(snags + 0.40 * (left + right)));
                half3 rgb = lerp(cordColor, face.rgb, faceAlpha / max(matte, 0.001));

                return half4(rgb, matte * fade * _Opacity * input.timing.y);
            }
            ENDHLSL
        }
    }
}
