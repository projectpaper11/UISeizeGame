Shader "UISeize/PaintedSkillVfx"
{
    Properties
    {
        [NoScaleOffset] _Art ("Painted skill atlas", 2D) = "white" {}
        [NoScaleOffset] _Fragments ("Painted fragment atlas", 2D) = "white" {}
        _BackgroundThreshold ("Background threshold", Vector) = (0, 0, 0, 0)
    }

    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" }
        Blend SrcAlpha OneMinusSrcAlpha
        Cull Off
        ZWrite Off
        ZTest LEqual

        Pass
        {
            Tags { "LightMode"="SRPDefaultUnlit" }
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_Art);
            SAMPLER(sampler_Art);
            TEXTURE2D(_Fragments);
            SAMPLER(sampler_Fragments);
            CBUFFER_START(UnityPerMaterial)
                float4 _BackgroundThreshold;
            CBUFFER_END

            struct Attributes
            {
                float3 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                float4 control : TEXCOORD1;
                half4 tint : COLOR;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float4 control : TEXCOORD1;
                half4 tint : COLOR;
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS);
                output.uv = input.uv;
                output.control = input.control;
                output.tint = input.tint;
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                bool fragment = input.control.x > 0.5;
                half4 color;
                float threshold;
                if (fragment)
                {
                    color = SAMPLE_TEXTURE2D(_Fragments, sampler_Fragments, input.uv);
                    threshold = _BackgroundThreshold.y;
                }
                else
                {
                    color = SAMPLE_TEXTURE2D(_Art, sampler_Art, input.uv);
                    threshold = _BackgroundThreshold.x;
                }
                if (threshold > 0)
                {
                    half value = max(color.r, max(color.g, color.b));
                    color.a *= smoothstep(threshold * 0.38, threshold, value);
                }
                color *= input.tint;
                color.rgb *= input.control.w;
                color.a *= 1.0 - smoothstep(input.control.z - 0.17, input.control.z, input.control.y);
                return color;
            }
            ENDHLSL
        }
    }
}
