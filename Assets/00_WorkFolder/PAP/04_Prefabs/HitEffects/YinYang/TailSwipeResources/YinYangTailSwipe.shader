Shader "UISeize/YinYangTailSwipe"
{
    Properties
    {
        _SweepDirection("Sweep Direction", Float) = 1
        _TailColor("Tail Body", Color) = (0.08, 0.08, 0.13, 1)
        [HDR] _EdgeColor("Tail Rim", Color) = (0.76, 0.81, 1.02, 1)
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
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float _SweepDirection;
                float4 _TailColor, _EdgeColor;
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
                float4 color : COLOR;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            Varyings Vert(Attributes input)
            {
                UNITY_SETUP_INSTANCE_ID(input);
                Varyings output = (Varyings)0;
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
                output.positionCS = TransformObjectToHClip(input.positionOS);
                output.uv = input.uv;
                output.color = input.color;
                return output;
            }

            float4 Frag(Varyings input) : SV_Target
            {
                // The red vertex channel stores normalized particle age.
                float age = saturate(input.color.r);
                float2 quadPosition = input.uv * 2.0 - 1.0;
                float2 arc = float2(quadPosition.x * _SweepDirection, quadPosition.y + 0.52);
                float angle = atan2(arc.x, arc.y + 0.00001);
                float progress = smoothstep(0.025, 0.59, age);
                float head = lerp(-1.49, 1.53, progress);
                float trailingAngle = head - angle;
                float tailSpan = lerp(0.96, 1.78, progress);
                float downTail = saturate(trailingAngle / tailSpan);
                float release = smoothstep(0.52, 0.95, age);

                // The front tapers to a curved tip, with weight in the trailing base.
                float radius = 0.52 + 0.103 * smoothstep(0.14, 0.49, downTail) - 0.125 * downTail * downTail;
                float halfWidth = lerp(0.009, 0.126, smoothstep(0.0, 0.82, downTail)) * lerp(1.0, 0.65, release);
                float offset = length(arc) - radius;
                float aa = clamp(fwidth(offset), 0.001, 0.017);
                float band = 1.0 - smoothstep(halfWidth - aa, halfWidth + aa, abs(offset));
                float arcGate = smoothstep(0.0, 0.075, trailingAngle)
                    * (1.0 - smoothstep(0.72, 1.0, downTail));
                float tailAlpha = band * arcGate * smoothstep(0.005, 0.11, age) * (1.0 - release);

                float rim = smoothstep(halfWidth * 0.53, max(halfWidth, 0.011), offset);
                float segment = 0.5 + 0.5 * cos(downTail * 46.0 - offset * 31.0);
                float scales = smoothstep(0.81, 0.96, segment) * smoothstep(0.16, 0.50, downTail)
                    * smoothstep(-halfWidth * 0.7, 0.0, offset) * (1.0 - rim);
                float3 tailColor = lerp(_TailColor.rgb, _EdgeColor.rgb, saturate(rim * 0.64 + scales * 0.25));

                float wakeMask = 1.0 - smoothstep(0.008, 0.015 + aa, abs(offset - halfWidth - 0.047));
                float wake = wakeMask * smoothstep(0.1, 0.32, downTail) * arcGate
                    * smoothstep(0.10, 0.28, age) * (1.0 - smoothstep(0.46, 0.79, age));
                float2 impact = float2(quadPosition.x * _SweepDirection, quadPosition.y);
                float crossRay = abs(impact.x - 0.34 * impact.y) / 0.37 + abs(impact.y) / 0.078;
                float shortRay = abs(impact.x + 0.31 * impact.y) / 0.073 + abs(impact.y) / 0.22;
                float flash = max(1.0 - smoothstep(0.20, 1.0, crossRay), 0.78 * (1.0 - smoothstep(0.18, 1.0, shortRay)));
                flash *= smoothstep(0.27, 0.33, age) * (1.0 - smoothstep(0.37, 0.59, age));

                float lightAlpha = max(wake * 0.54, flash);
                float visibleTail = tailAlpha * (1.0 - lightAlpha);
                float alpha = visibleTail + lightAlpha;
                float3 lightColor = _EdgeColor.rgb * (0.83 + 0.43 * flash);
                float3 color = (tailColor * visibleTail + lightColor * lightAlpha) / max(alpha, 0.0001);
                float border = 1.0 - smoothstep(0.94, 1.0, max(abs(quadPosition.x), abs(quadPosition.y)));
                return float4(color, alpha * border * input.color.a);
            }
            ENDHLSL
        }
    }
}
