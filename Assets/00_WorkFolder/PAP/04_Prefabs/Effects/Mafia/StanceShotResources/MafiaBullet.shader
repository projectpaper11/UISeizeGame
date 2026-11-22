Shader "UISeize/MafiaBullet"
{
    Properties
    {
        [Toggle] _Trail ("Trail", Float) = 0
        [HDR] _Hot ("Hot core", Color) = (1.58, 1.19, 0.76, 1)
        _Brass ("Brass", Color) = (0.76, 0.39, 0.20, 1)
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
                float _Trail;
                half4 _Hot, _Brass;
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
                half4 color : COLOR;
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS);
                output.uv = input.uv;
                output.color = input.color;
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float2 p = input.uv * 2.0 - 1.0;
                if (_Trail > 0.5)
                {
                    float alpha = 1.0 - smoothstep(0.21, 1.0, abs(p.y));
                    return half4(lerp(_Hot.rgb, _Brass.rgb, abs(p.y)), alpha * input.color.a);
                }

                float bulletWidth = 0.48 * (1.0 - smoothstep(0.23, 0.93, p.y));
                float body = (1.0 - smoothstep(bulletWidth, bulletWidth + 0.13, abs(p.x)))
                    * smoothstep(-0.59, -0.42, p.y) * (1.0 - smoothstep(0.83, 0.99, p.y));
                float gleam = (1.0 - smoothstep(0.03, 0.26, abs(p.x + 0.11)))
                    * smoothstep(-0.40, 0.02, p.y);
                return half4(lerp(_Brass.rgb, _Hot.rgb, gleam), body * input.color.a);
            }
            ENDHLSL
        }
    }
}
