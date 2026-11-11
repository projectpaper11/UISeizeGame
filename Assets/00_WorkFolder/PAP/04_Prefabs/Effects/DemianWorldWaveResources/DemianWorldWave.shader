Shader "UISeize/DemianWorldWave"
{
    Properties
    {
        _MainTex("Feather Texture", 2D) = "white" {}
        [HDR] _BodyColor("Body", Color) = (0.98, 0.93, 0.8, 1)
        [HDR] _EdgeColor("Edge", Color) = (1.3, 1.05, 0.63, 1)
        _Opacity("Opacity", Range(0, 1)) = 1
        _Mode("0 Impact, 1 Wave, 2 Shard, 3 Feather", Float) = 1
        _BandWidth("Wave Width", Range(0.02, 0.22)) = 0.09
        _Roughness("Wave Edge Roughness", Range(0, 0.06)) = 0.02
        [Enum(UnityEngine.Rendering.BlendMode)] _DstBlend("Destination Blend", Float) = 10
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" }
        Blend SrcAlpha [_DstBlend]
        Cull Off
        ZWrite Off

        Pass
        {
            Tags { "LightMode"="SRPDefaultUnlit" }
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);
            CBUFFER_START(UnityPerMaterial)
            half4 _BodyColor, _EdgeColor;
            float _Opacity, _Mode, _BandWidth, _Roughness;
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

            Varyings vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS);
                output.uv = input.uv;
                output.color = input.color;
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                float2 p = input.uv * 2.0 - 1.0;
                half3 rgb;
                float coverage;

                if (_Mode > 2.5)
                {
                    half4 feather = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv);
                    rgb = feather.rgb * _BodyColor.rgb;
                    coverage = feather.a;
                }
                else if (_Mode > 1.5)
                {
                    float taper = max(0.0, 1.0 - abs(p.y));
                    float edge = abs(p.x + p.y * 0.08) - 0.32 * taper;
                    coverage = (1.0 - smoothstep(-0.02, 0.035, edge)) * smoothstep(0.0, 0.16, taper);
                    rgb = lerp(_BodyColor.rgb, _EdgeColor.rgb, smoothstep(-0.12, 0.01, edge));
                }
                else
                {
                    float radius = length(p);
                    float angle = atan2(p.y, p.x + 0.000001);
                    if (_Mode > 0.5)
                    {
                        float irregularity = 0.55 * cos(angle * 8.0) + 0.30 * sin(angle * 15.0) + 0.15 * cos(angle * 23.0);
                        float distance = radius - (0.69 + _Roughness * irregularity);
                        float aa = max(fwidth(distance), 0.002);
                        float band = 1.0 - smoothstep(_BandWidth - aa, _BandWidth + aa, abs(distance));
                        float crest = 1.0 - smoothstep(0.010, 0.027 + aa, abs(distance - _BandWidth * 0.65));
                        float skirt = exp2(-24.0 * distance * distance / max(_BandWidth, 0.015));
                        coverage = max(band, 0.18 * skirt) * (1.0 - smoothstep(0.90, 1.0, radius));
                        rgb = lerp(_BodyColor.rgb, _EdgeColor.rgb, crest);
                    }
                    else
                    {
                        float teeth = pow(saturate(0.5 + 0.5 * cos(angle * 7.0 + 0.23 * sin(angle * 3.0))), 3.0);
                        float silhouette = radius - (0.45 + 0.31 * teeth);
                        float aa = max(fwidth(silhouette), 0.003);
                        coverage = 1.0 - smoothstep(-aa, aa, silhouette);
                        float edge = smoothstep(-0.085, -0.01, silhouette);
                        rgb = lerp(_BodyColor.rgb, _EdgeColor.rgb, max(edge, 0.42 * (1.0 - smoothstep(0.12, 0.44, radius))));
                    }
                }

                return half4(rgb * input.color.rgb, saturate(coverage * input.color.a * _Opacity));
            }
            ENDHLSL
        }
    }
}
