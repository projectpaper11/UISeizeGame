Shader "UISeize/DragonAscensionBurst"
{
    Properties
    {
        [HDR] _White("White Flash", Color) = (2.08, 2.10, 2.18, 1)
        _Ink("Black Ink", Color) = (0.015, 0.017, 0.023, 1)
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
                float4 _White, _Ink;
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

            // Black and white channels hold independent coverage masks.
            float2 DrawBurst(float2 quadPosition, float age, float beat, float size, float rotation)
            {
                float elapsed = age - beat;
                float expansion = smoothstep(0.0, 0.21, elapsed);
                float pulse = step(0.0, elapsed) * (1.0 - smoothstep(0.055, 0.23, elapsed));
                float2 localPosition = quadPosition / (size * lerp(0.46, 1.0, expansion));
                float radius = length(localPosition);
                float angle = atan2(localPosition.y, localPosition.x + 0.00001) + rotation;
                float uneven = 0.68 + 0.29 * sin(angle * 3.0 + 0.7);
                float teeth = pow(saturate(0.5 + 0.5 * cos(angle * 7.0)), 5.0);
                float inkRadius = 0.28 + uneven * 0.82 * teeth;
                float ink = (1.0 - smoothstep(inkRadius - 0.014, inkRadius + 0.027, radius)) * pulse;
                float rim = (1.0 - smoothstep(0.015, 0.033, abs(radius - inkRadius)))
                    * pulse * (0.35 + 0.65 * teeth);
                float whiteRadius = lerp(0.72, 0.29, smoothstep(0.0, 0.15, elapsed));
                float star = 1.0 - smoothstep(0.39, 1.0, radius / whiteRadius)
                    + 0.55 * teeth * (1.0 - smoothstep(0.47, 1.08, radius));
                star *= step(0.0, elapsed) * (1.0 - smoothstep(0.031, 0.125, elapsed));
                return float2(ink, saturate(max(rim, star)));
            }

            float2 DrawBeam(float2 quadPosition, float age)
            {
                float rise = smoothstep(0.30, 0.46, age);
                float retreat = smoothstep(0.53, 0.76, age);
                float y = quadPosition.y;
                float tip = lerp(-0.53, 0.95, rise);
                float bottom = lerp(-0.67, 0.28, retreat);
                float vertical = smoothstep(bottom, bottom + 0.15, y) * (1.0 - smoothstep(tip - 0.10, tip, y));
                float pulse = smoothstep(0.30, 0.365, age) * (1.0 - smoothstep(0.49, 0.72, age));
                float width = lerp(0.064, 0.019, retreat);
                float tearing = 0.012 * sin(y * 87.0 + age * 58.0) + 0.007 * sin(y * 157.0);
                float crossSection = abs(quadPosition.x + tearing);
                float core = 1.0 - smoothstep(width * 0.34, width, crossSection);
                float halo = (1.0 - smoothstep(width, width + 0.095, crossSection)) * 0.22;
                float fan = abs(quadPosition.x) - (0.093 + 0.30 * saturate(y + 0.53));
                float brush = 0.53 + 0.47 * sin(y * 43.0 + age * 26.0);
                float wing = (1.0 - smoothstep(0.004, 0.039, abs(fan))) * (0.48 + 0.52 * brush);
                float edge = (1.0 - smoothstep(0.001, 0.010, abs(fan - 0.044))) * brush * 0.52;
                return float2(wing, saturate(core + halo + edge)) * vertical * pulse;
            }

            float4 Frag(Varyings input) : SV_Target
            {
                // Red carries normalized age from Color over Lifetime.
                float age = saturate(input.color.r);
                float2 quadPosition = input.uv * 2.0 - 1.0;
                float2 blast = DrawBurst(quadPosition - float2(0.0, -0.56), age, 0.115, 0.30, 0.2);
                blast = max(blast, DrawBurst(quadPosition - float2(-0.17, -0.31), age, 0.223, 0.32, 0.7));
                blast = max(blast, DrawBurst(quadPosition - float2(0.18, -0.14), age, 0.300, 0.31, 0.1));
                blast = max(blast, DrawBurst(quadPosition, age, 0.384, 0.52, 0.4));
                blast = max(blast, DrawBurst(quadPosition - float2(-0.21, 0.26), age, 0.471, 0.28, 0.8));
                blast = max(blast, DrawBurst(quadPosition - float2(0.03, 0.53), age, 0.566, 0.43, 0.0));
                blast = max(blast, DrawBurst(quadPosition - float2(0.15, 0.76), age, 0.645, 0.30, 0.5));
                float2 coverage = max(blast, DrawBeam(quadPosition, age));
                float ink = coverage.x * (1.0 - coverage.y);
                float alpha = ink + coverage.y;
                float3 color = (_Ink.rgb * ink + _White.rgb * coverage.y) / max(alpha, 0.0001);
                float frame = 1.0 - smoothstep(0.90, 1.0, max(abs(quadPosition.x), abs(quadPosition.y)));
                return float4(color, alpha * frame * input.color.a);
            }
            ENDHLSL
        }
    }
}
