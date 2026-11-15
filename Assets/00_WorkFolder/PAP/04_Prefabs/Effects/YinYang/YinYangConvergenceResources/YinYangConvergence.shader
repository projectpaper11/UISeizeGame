Shader "UISeize/YinYangConvergence"
{
    Properties
    {
        _DragonInk("Original Dragon Ink", 2D) = "white" {}
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off
        Pass
        {
            Tags { "LightMode"="SRPDefaultUnlit" }
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_DragonInk);
            SAMPLER(sampler_DragonInk);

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

            float2 OrbitOffset(float age)
            {
                float angle = 0.18 + 12.56637 * (0.48 * age + 0.52 * age * age);
                float radius = 0.56 * (1.0 - smoothstep(0.12, 0.995, age));
                return radius * float2(cos(angle), sin(angle));
            }

            float Orb(float2 offset, float lightInk)
            {
                // Sample the two separate ink pearls painted into DragonYinYang.png.
                float2 center = lerp(float2(0.396, 0.327), float2(0.518, 0.662), lightInk);
                float2 region = lerp(float2(0.062, 0.061), float2(0.053, 0.057), lightInk);
                float4 sourceInk = SAMPLE_TEXTURE2D(_DragonInk, sampler_DragonInk, center + offset * region);
                float tone = lerp(1.0 - sourceInk.r, sourceInk.r, lightInk);
                float crop = 1.0 - smoothstep(0.91, 1.035, length(offset));
                return sourceInk.a * smoothstep(0.36, 0.71, tone) * crop;
            }

            float4 ComposeInk(float2 coverage, float brightness)
            {
                float whiteAlpha = saturate(coverage.y);
                float blackAlpha = saturate(coverage.x) * (1.0 - whiteAlpha);
                float alpha = whiteAlpha + blackAlpha;
                float3 color = (float3(0.019, 0.021, 0.026) * blackAlpha
                    + float3(1.0, 0.99, 0.96) * (brightness * whiteAlpha)) / max(alpha, 0.0001);
                return float4(color, alpha);
            }

            float4 DrawOrbs(float2 quad, float age)
            {
                float2 orbit = OrbitOffset(age);
                float2 past = OrbitOffset(max(0.0, age - 0.061));
                float size = lerp(0.202, 0.144, smoothstep(0.74, 1.0, age));
                float black = Orb((quad - orbit) / size, 0.0);
                float white = Orb((quad + orbit) / size, 1.0);
                float trail = 0.29 * smoothstep(0.07, 0.25, age) * (1.0 - smoothstep(0.78, 0.99, age));
                black = max(black, Orb((quad - past) / (size * 0.80), 0.0) * trail);
                white = max(white, Orb((quad + past) / (size * 0.80), 1.0) * trail);
                float4 ink = ComposeInk(float2(black, white), 1.08);
                ink.a *= smoothstep(0.0, 0.07, age) * (1.0 - smoothstep(0.971, 1.0, age));
                return ink;
            }

            float4 Frag(Varyings input) : SV_Target
            {
                // Red carries normalized particle age.
                float age = saturate(input.color.r);
                float2 quad = input.uv * 2.0 - 1.0;
                float4 ink = DrawOrbs(quad, age);
                ink.a *= input.color.a;
                return ink;
            }
            ENDHLSL
        }
    }
}
