Shader "UISeize/DollSummon"
{
    Properties
    {
        [Enum(Threads,0,Ink,1)] _Mode ("Layer", Float) = 0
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

            CBUFFER_START(UnityPerMaterial)
                float _Mode, _Opacity;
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

            float Thread(float2 uv, float x, float end, float curve, float width)
            {
                float bend = (1.0 - uv.y) * (1.0 - uv.y) * curve;
                float distance = abs(uv.x - x - bend);
                float aa = max(0.0015, fwidth(uv.x) * 0.7);
                float filament = 1.0 - smoothstep(width, width + aa, distance);
                return filament * smoothstep(end - 0.012, end + 0.019, uv.y);
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float2 uv = input.uv;
                float2 p = uv * 2.0 - 1.0;
                float age = saturate(input.timing.x);
                float alpha;
                half3 color;

                if (_Mode < 0.5)
                {
                    float fall = saturate((age - 0.19) / 0.406);
                    float end = lerp(1.0, 0.71, smoothstep(0.0, 0.19, age)) - 0.29 * fall * fall;
                    float loose = sin(fall * 3.14159) * 0.12;
                    float left = Thread(uv, 0.33, end + 0.026, -0.16 + loose, 0.0060);
                    float center = Thread(uv, 0.51, end - 0.018, 0.12 - loose, 0.0042);
                    float right = Thread(uv, 0.66, end + 0.057, 0.20 - loose, 0.0054);
                    float ink = max(left * 0.86, max(center * 0.59, right));
                    float ends = 1.0 - smoothstep(0.015, 0.10, abs(uv.y - end));
                    color = lerp(_Tint.rgb, _Accent.rgb, ends * 0.64);
                    alpha = ink * (1.0 - smoothstep(0.93, 1.0, uv.y))
                        * (1.0 - smoothstep(0.57, 0.98, age));
                }
                else
                {
                    float width = lerp(0.15, 0.97, 1.0 - pow(1.0 - age, 3.0));
                    float x = p.x / width;
                    float taper = saturate(1.0 - abs(x));
                    float band = p.y - 0.13 * x - 0.07 * sin(x * 8.0);
                    float grain = sin(x * 83.0 + p.y * 20.0) * 0.045;
                    float edge = abs(band) - taper * (0.55 + grain);
                    float smear = 1.0 - smoothstep(-0.045, 0.135, edge);
                    float scratch = 1.0 - smoothstep(0.02, 0.08, abs(band - 0.29 * taper));
                    float brokenEdge = scratch * taper * smoothstep(-0.3, 0.62, sin(x * 26.0));
                    color = lerp(_Tint.rgb, _Accent.rgb, brokenEdge * (1.0 - age) * 0.52);
                    alpha = smear * smoothstep(0.018, 0.14, taper) * smoothstep(0.0, 0.07, age)
                        * (1.0 - smoothstep(0.18, 1.0, age));
                }

                return half4(color, alpha * _Opacity * input.timing.y);
            }
            ENDHLSL
        }
    }
}
