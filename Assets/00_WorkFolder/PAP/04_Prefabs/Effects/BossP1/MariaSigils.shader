Shader "UISeize/MariaSigils"
{
    Properties
    {
        [NoScaleOffset] _ArtTex ("Maria painted silhouette", 2D) = "white" {}
        [NoScaleOffset] _BrushTex ("Maria dry-brush impact", 2D) = "white" {}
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

            TEXTURE2D(_ArtTex);
            SAMPLER(sampler_ArtTex);
            TEXTURE2D(_BrushTex);
            SAMPLER(sampler_BrushTex);

            struct Attributes
            {
                float3 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                float2 paint : TEXCOORD1;
                half4 color : COLOR;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float2 paint : TEXCOORD1;
                half4 color : COLOR;
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS);
                output.uv = input.uv;
                output.paint = input.paint;
                output.color = input.color;
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                half4 tex = 1;
                if (input.paint.x > 4.5)
                {
                    float edge = abs(input.uv.y * 2.0 - 1.0);
                    float grain = frac(sin(dot(floor(input.uv * float2(62.0, 91.0)), float2(14.17, 38.33))) * 15937.77);
                    float fibers = 0.73 + 0.13 * sin(input.uv.y * 186.0 + input.uv.x * 5.7) + 0.14 * grain;
                    float tear = 0.88 + 0.09 * sin(input.uv.x * 61.0) - 0.09 * grain;
                    tex.a = (1.0 - smoothstep(tear - 0.24, tear, edge)) * fibers;
                }
                else if (input.paint.x > 3.5)
                {
                    tex.a = SAMPLE_TEXTURE2D(_ArtTex, sampler_ArtTex, input.uv).a;
                }
                else if (input.paint.x > 1.5)
                {
                    tex = SAMPLE_TEXTURE2D(_BrushTex, sampler_BrushTex, input.uv);
                    if (input.paint.x > 2.5)
                        tex.rgb = 1;
                }
                else if (input.paint.x > 0.5)
                {
                    tex = SAMPLE_TEXTURE2D(_ArtTex, sampler_ArtTex, input.uv);
                }

                half4 color = tex * input.color;
                color.rgb *= input.paint.y;
                return color;
            }
            ENDHLSL
        }
    }
}
