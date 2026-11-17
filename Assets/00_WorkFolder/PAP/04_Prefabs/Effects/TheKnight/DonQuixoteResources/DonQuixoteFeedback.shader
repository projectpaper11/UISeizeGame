Shader "UISeize/DonQuixoteFeedback"
{
    Properties
    {
        [Enum(Graze,0,Strike,1,Heal,2,Shield,3,Fragment,4)] _Mode ("Layer", Float) = 0
        _Opacity ("Opacity", Range(0,1)) = 1
        _Tint ("Tint", Color) = (0.39, 0.54, 0.69, 1)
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
                half4 _Tint, _Light;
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


            float Sliver(float2 p, float2 axis, float reach, float width, float aa)
            {
                float advance = dot(p, axis);
                float crosswind = dot(p, float2(-axis.y, axis.x));
                float taper = saturate(1.0 - abs(advance) / reach);
                return (1.0 - smoothstep(0.0, aa, abs(crosswind) - width * taper * taper))
                    * smoothstep(0.0, 0.14, taper);
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float2 p = input.uv * 2.0 - 1.0;
                float age = saturate(input.timing.x);
                float aa = clamp(fwidth(p.x) * 0.8, 0.004, 0.03);
                float opacity;
                float bright;

                if (_Mode < 0.5)
                {
                    float fly = smoothstep(0.0, 0.76, age);
                    float2 q = p - float2(0.0, -0.31 + fly * 0.59);
                    float wind = Sliver(q - float2(0.31, 0.0), float2(0.17, 0.986), 0.68, 0.060, aa);
                    float wake = Sliver(q + float2(0.35, 0.2), float2(0.26, 0.966), 0.53, 0.049, aa);
                    float swish = Sliver(q - float2(-0.25, 0.18), float2(0.14, 0.99), 0.58, 0.028, aa);
                    opacity = max(wind, max(wake * 0.59, swish)) * (1.0 - smoothstep(0.27, 0.94, age));
                    bright = wind * (0.76 - age * 0.48);
                }
                else if (_Mode < 1.5)
                {
                    float burst = 1.0 - pow(1.0 - age, 4.5);
                    float2 q = p / lerp(0.45, 1.02, burst);
                    float blade = Sliver(q, float2(0.83, 0.557), 0.95, 0.13, aa);
                    float second = Sliver(q, float2(-0.68, 0.733), 0.75, 0.082, aa);
                    float needle = Sliver(q - float2(0.04, 0.12), float2(0.88, 0.48), 0.65, 0.040, aa);
                    float flash = 1.0 - smoothstep(0.10, 0.36, abs(q.x) + abs(q.y) * 1.17);
                    opacity = max(max(blade, second * 0.74), max(needle, flash * 0.83))
                        * (1.0 - smoothstep(0.22, 0.90, age));
                    bright = max(flash, blade * 0.84);
                }
                else if (_Mode < 2.5)
                {
                    float lift = saturate(age / 0.72);
                    float2 q = p - float2(0.0, -0.47 + lift * 0.82);
                    float ellipse = length(q * float2(1.07, 2.0));
                    float side = atan2(q.y, q.x + 0.00001);
                    float thicken = 1.0 - smoothstep(0.02, 0.09, abs(ellipse - lerp(0.49, 0.82, lift)));
                    float loops = thicken * smoothstep(-0.73, 0.36, sin(side * 2.0 - lift * 6.1));
                    float glint = Sliver(q, float2(0.0, 1.0), 0.47, 0.097, aa)
                        * (1.0 - smoothstep(0.26, 0.67, age));
                    opacity = max(loops * 0.84, glint) * smoothstep(0.0, 0.15, age)
                        * (1.0 - smoothstep(0.53, 0.98, age));
                    bright = max(loops * 0.73, glint);
                }
                else if (_Mode < 3.5)
                {
                    float open = smoothstep(0.0, 0.28, age);
                    float2 q = p / lerp(0.46, 1.0, open);
                    float sides = abs(q.x) + max(0.0, -q.y) * 0.60 - 0.59;
                    float crest = max(q.y - 0.66 + abs(q.x) * 0.39, -q.y - 0.71);
                    float rim = max(sides, crest);
                    float outline = 1.0 - smoothstep(0.024, 0.056, abs(rim));
                    float glass = (1.0 - smoothstep(-0.21, 0.0, rim)) * 0.23;
                    float shine = (1.0 - smoothstep(0.047, 0.15, abs(q.x - q.y * 0.7 + 0.46 - age * 1.36)))
                        * (1.0 - smoothstep(-0.033, 0.0, rim)) * (1.0 - smoothstep(0.38, 0.83, age));
                    opacity = max(outline, max(glass, shine * 0.69)) * open
                        * (1.0 - smoothstep(0.57, 0.99, age));
                    bright = max(outline * 0.71, shine);
                }
                else
                {
                    float facet = abs(p.x - 0.12 * p.y) * 2.1 + abs(p.y);
                    opacity = (1.0 - smoothstep(0.7, 1.0, facet)) * (1.0 - smoothstep(0.17, 0.98, age));
                    bright = smoothstep(-0.4, 0.21, p.x) * (1.0 - age * 0.63);
                }
                float edge = 1.0 - smoothstep(0.87, 1.0, max(abs(p.x), abs(p.y)));
                return half4(lerp(_Tint.rgb, _Light.rgb, bright), opacity * input.timing.y * _Opacity * edge);
            }
            ENDHLSL
        }
    }
}
