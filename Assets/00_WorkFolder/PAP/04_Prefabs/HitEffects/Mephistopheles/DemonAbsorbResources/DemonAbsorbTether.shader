Shader "UISeize/DemonAbsorbTether"
{
    Properties
    {
        _Ink("Shadow", Color) = (0.08, 0.038, 0.15, 1)
        [HDR] _Rim("Violet Edge", Color) = (0.88, 0.45, 1.64, 1)
        _BodyWidth("Body Half Width", Range(0.01, 0.10)) = 0.041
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
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _Ink, _Rim;
                float _BodyWidth;
            CBUFFER_END

            struct Attributes
            {
                float3 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 positionWS : TEXCOORD1;
                float4 color : COLOR;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            Varyings vert(Attributes input)
            {
                UNITY_SETUP_INSTANCE_ID(input);
                Varyings output = (Varyings)0;
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
                output.positionCS = TransformObjectToHClip(input.positionOS);
                output.positionWS = TransformObjectToWorld(input.positionOS);
                output.uv = input.uv;
                output.color = input.color;
                return output;
            }

            // Line UV.x starts at the animated end and increases toward the caster.
            float2 Hook(float across, float hookProgress, float side, float spread, float aa)
            {
                float progress = saturate(hookProgress);
                float curl = (1.0 - progress) * smoothstep(0.0, 0.32, progress);
                float center = side * spread * curl;
                float halfWidth = 0.014 * smoothstep(0.0, 0.30, progress);
                float distanceToEdge = abs(across - center);
                float gate = smoothstep(0.015, 0.13, hookProgress) * (1.0 - smoothstep(0.82, 1.0, hookProgress));
                float silhouette = 1.0 - smoothstep(halfWidth - aa, halfWidth + aa, distanceToEdge);
                float edge = smoothstep(halfWidth * 0.40, max(halfWidth, 0.001), distanceToEdge);
                return float2(silhouette, silhouette * edge) * gate;
            }

            float4 frag(Varyings input) : SV_Target
            {
                float along = saturate(input.uv.x);
                float across = input.uv.y - 0.5;
                float aa = clamp(fwidth(across), 0.0007, 0.009);
                float2 uvDx = ddx(input.uv), uvDy = ddy(input.uv);
                float3 worldDx = ddx(input.positionWS), worldDy = ddy(input.positionWS);
                float determinant = uvDx.x * uvDy.y - uvDx.y * uvDy.x;
                float worldLength = length(worldDx * uvDy.y - worldDy * uvDx.y) / max(abs(determinant), 0.00000001);
                float hookSpan = clamp(0.78 / max(worldLength, 0.12), 0.025, 0.80);

                float width = _BodyWidth * lerp(1.06, 0.52, smoothstep(0.18, 1.0, along));
                width *= 0.78 + 0.22 * smoothstep(0.0, 0.09, along);
                float edgeDistance = abs(across) - width;
                float body = 1.0 - smoothstep(-aa, aa, edgeDistance);
                float rim = body * smoothstep(-0.009, -0.001, edgeDistance);
                float2 hooks = max(Hook(across, along / hookSpan, 1.0, 0.19, aa),
                    Hook(across, along / (hookSpan * 0.83), -1.0, 0.16, aa));

                float flowPhase = along * 21.0 - _Time.y * 21.0;
                float flow = smoothstep(0.50, 0.98, sin(flowPhase));
                float thinFilament = 1.0 - smoothstep(0.004, 0.012, abs(across + 0.007));
                float glimmer = thinFilament * body * flow;
                float halo = (1.0 - smoothstep(width, width + 0.026, abs(across))) * 0.17;

                float coverage = max(max(body, hooks.x), halo);
                float edgeLight = saturate(max(rim, hooks.y) * 0.83 + glimmer * 0.43);
                float3 rgb = lerp(_Ink.rgb, _Rim.rgb, edgeLight);
                float endFade = smoothstep(0.0, 0.018, along) * (1.0 - smoothstep(0.967, 1.0, along));
                return float4(rgb * input.color.rgb, coverage * endFade * input.color.a);
            }
            ENDHLSL
        }
    }
}
