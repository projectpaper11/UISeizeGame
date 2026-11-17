Shader "UISeize/MafiaCounterBurst"
{
    Properties
    {
        [Enum(Cut,0,Droplet,1)] _Mode ("Layer", Float) = 0
        _Opacity ("Opacity", Range(0,1)) = 1
        _Ink ("Dark Blood", Color) = (0.13, 0.018, 0.037, 1)
        _Blood ("Blood", Color) = (0.67, 0.064, 0.118, 1)
        [HDR] _Light ("Cut Glint", Color) = (1.26, 0.88, 0.91, 1)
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
                half4 _Ink, _Blood, _Light;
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
                output.timing = input.color.ra;
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float2 p = input.uv * 2.0 - 1.0;
                float age = saturate(input.timing.x);
                float aa = clamp(fwidth(p.x) * 0.7, 0.005, 0.022);
                float alpha;
                half3 rgb;
                if (_Mode < 0.5)
                {
                    float2 axis = float2(0.91, 0.414);
                    float along = dot(p, axis);
                    float side = dot(p, float2(-axis.y, axis.x));
                    float edge = side - 0.11 * along * along - 0.009 * sin(along * 33.0);
                    float advance = lerp(-0.82, 0.86, smoothstep(0.0, 0.27, age));
                    float write = 1.0 - smoothstep(-0.016, 0.053, along - advance);
                    float tip = saturate(1.0 - abs(along) / 0.85);
                    float width = pow(tip, 0.71) * (0.052 + 0.014 * sin(along * 17.0 + 2.0));
                    float slit = (1.0 - smoothstep(width, width + aa, abs(edge))) * write
                        * smoothstep(0.0, 0.13, tip);
                    float wetEdge = (1.0 - smoothstep(width * 0.20, width * 0.65 + aa, abs(edge + 0.012)))
                        * slit;
                    float glint = (1.0 - smoothstep(0.008, 0.032 + aa, abs(edge - 0.024)))
                        * (1.0 - smoothstep(0.11, 0.39, abs(along - advance + 0.16)))
                        * write * smoothstep(0.0, 0.14, tip) * (1.0 - smoothstep(0.14, 0.39, age));
                    rgb = lerp(_Ink.rgb, _Blood.rgb, saturate(wetEdge * 0.98 + slit * 0.11));
                    rgb = lerp(rgb, _Light.rgb, glint * 0.76);
                    alpha = max(slit * 0.94, glint * 0.65) * (1.0 - smoothstep(0.45, 0.99, age));
                }
                else
                {
                    float2 drop = float2(p.x - p.y * 0.14, p.y - 0.055);
                    float taper = lerp(0.44, 1.08, smoothstep(-0.75, 0.60, drop.y));
                    drop.x /= taper;
                    float shape = length(drop * float2(2.7, 1.17));
                    float wet = 1.0 - smoothstep(0.71, 0.88, length((drop - float2(-0.10, 0.17)) * float2(4.5, 3.9)));
                    rgb = lerp(_Blood.rgb, _Light.rgb, wet * (1.0 - age) * 0.35);
                    alpha = (1.0 - smoothstep(0.91, 1.01, shape)) * (1.0 - smoothstep(0.25, 0.99, age));
                }
                return half4(rgb, alpha * _Opacity * input.timing.y);
            }
            ENDHLSL
        }
    }
}
