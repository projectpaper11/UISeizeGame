Shader "UISeize/DemonAbsorbSeal"
{
    Properties
    {
        [PerRendererData] _MainTex("Sprite Geometry", 2D) = "white" {}
        _Ink("Seal Shadow", Color) = (0.075, 0.04, 0.125, 1)
        [HDR] _Rim("Seal Light", Color) = (1.05, 0.58, 1.70, 1)
    }

    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" "CanUseSpriteAtlas"="False" }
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
            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/Core2D.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _Ink, _Rim;
            CBUFFER_END

            struct Attributes { COMMON_2D_INPUTS float4 color : COLOR; };
            struct Varyings { COMMON_2D_OUTPUTS float4 color : COLOR; };

            Varyings vert(Attributes input)
            {
                UNITY_SETUP_INSTANCE_ID(input);
                SetUpSpriteInstanceProperties();
                Varyings output = (Varyings)0;
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
                input.positionOS = UnityFlipSprite(input.positionOS, unity_SpriteProps.xy);
                output.positionCS = TransformObjectToHClip(input.positionOS);
                output.uv = input.uv;
                output.color = input.color * unity_SpriteColor;
                return output;
            }

            float4 frag(Varyings input) : SV_Target
            {
                float2 mark = input.uv * 2.0 - 1.0;
                float horizontal = abs(mark.x);
                float eye = abs(mark.y + 0.09) + 0.54 * horizontal + 0.31 * horizontal * horizontal - 0.365;
                float hornProgress = saturate((mark.y - 0.01) / 0.74);
                float hornCenter = 0.32 + 0.41 * hornProgress - 0.075 * hornProgress * hornProgress;
                float hornWidth = lerp(0.145, 0.001, hornProgress);
                float horn = max(abs(horizontal - hornCenter) - hornWidth,
                    max(0.01 - mark.y, mark.y - 0.75));
                float fang = max(horizontal - 0.19 * saturate((mark.y + 0.77) / 0.52),
                    max(-0.77 - mark.y, mark.y + 0.25));
                float silhouette = min(eye, min(horn, fang));
                float aa = clamp(fwidth(silhouette), 0.004, 0.035);
                float coverage = 1.0 - smoothstep(-aa, aa, silhouette);
                float bevel = smoothstep(-0.100, -0.014, silhouette);
                float pupil = 1.0 - smoothstep(0.82, 1.0,
                    horizontal / 0.092 + abs(mark.y + 0.08) / 0.235);
                float eyeLight = (1.0 - smoothstep(-0.005, 0.02, eye + 0.12)) * (1.0 - pupil);
                float glint = (1.0 - smoothstep(0.0, 0.09, length(mark - float2(-0.15, 0.035)))) * eyeLight;
                float3 rgb = lerp(_Ink.rgb, _Rim.rgb, saturate(max(bevel * 0.68, eyeLight * 0.60) + glint * 0.35));
                return float4(rgb * input.color.rgb, coverage * input.color.a);
            }
            ENDHLSL
        }
    }
}
