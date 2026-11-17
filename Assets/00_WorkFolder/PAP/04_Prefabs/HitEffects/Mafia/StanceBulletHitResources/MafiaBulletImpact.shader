Shader "UISeize/MafiaBulletImpact"
{
    Properties
    {
        [Enum(Burst,0,Fragment,1)] _Mode ("Layer", Float) = 0
        _Opacity ("Opacity", Range(0, 1)) = 1
        _Ink ("Powder", Color) = (0.10, 0.064, 0.047, 1)
        _Brass ("Brass", Color) = (0.91, 0.41, 0.14, 1)
        [HDR] _Flash ("Hot Core", Color) = (1.82, 1.41, 0.93, 1)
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
                half4 _Ink, _Brass, _Flash;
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

            float Wedge(float2 p, float2 axis, float length, float width, float aa)
            {
                float along = dot(p, axis);
                float across = dot(p, float2(-axis.y, axis.x));
                float taper = saturate(1.0 - along / length);
                float edge = abs(across) - width * taper * taper;
                return (1.0 - smoothstep(0.0, aa, edge))
                    * smoothstep(-0.16, -0.025, along)
                    * (1.0 - smoothstep(length * 0.82, length, along));
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float2 p = input.uv * 2.0 - 1.0;
                float age = saturate(input.timing.x);
                float aa = clamp(fwidth(p.x) * 0.8, 0.005, 0.025);
                float alpha;
                half3 color;

                if (_Mode < 0.5)
                {
                    // Local +Y matches the projectile's approach direction.
                    float expansion = lerp(0.43, 1.13, 1.0 - pow(1.0 - age, 5.0));
                    float2 q = p / expansion;
                    float forward = Wedge(q, float2(0.0, 1.0), 0.89, 0.25, aa);
                    float back = Wedge(q, float2(-0.12, -0.99), 0.48, 0.14, aa);
                    float upper = Wedge(q, float2(-0.90, 0.44), 0.78, 0.13, aa);
                    float lower = Wedge(q, float2(0.96, 0.28), 0.67, 0.14, aa);
                    float clipSpark = Wedge(q, float2(0.77, -0.63), 0.49, 0.075, aa);
                    float bloom = 1.0 - smoothstep(0.02, 0.33, length(q * float2(0.86, 1.35)));
                    float brightness = 1.0 - smoothstep(0.07, 0.35, age);
                    float burst = max(max(forward, back), max(upper, max(lower, clipSpark)));
                    burst = max(burst, bloom) * brightness;

                    float wave = smoothstep(0.06, 0.71, age);
                    float2 ringP = float2(p.x * 1.02, (p.y - 0.11 * wave) * 1.19);
                    float arc = atan2(ringP.y, ringP.x + 0.00001);
                    float amount = smoothstep(0.01, 0.13, age) * (1.0 - smoothstep(0.27, 0.91, age));
                    float r = length(ringP);
                    float broken = smoothstep(-0.50, 0.52, sin(arc * 4.0 + 0.5));
                    float radius = lerp(0.21, 0.89, wave);
                    float shock = (1.0 - smoothstep(0.022, 0.067, abs(r - radius))) * broken * amount;
                    float powder = (1.0 - smoothstep(0.06, 0.16, abs(r - radius * 0.87)))
                        * smoothstep(-0.66, 0.74, sin(arc * 7.0 + 1.2)) * amount * 0.45;
                    float rearAlpha = max(shock * 0.76, powder);
                    float composed = burst + rearAlpha * (1.0 - burst);
                    half3 cool = lerp(_Ink.rgb, _Brass.rgb, shock * 0.92);
                    half3 hot = lerp(_Brass.rgb, _Flash.rgb, saturate(0.34 + bloom * 0.65 + brightness * 0.14));
                    color = lerp(cool, hot, burst / max(composed, 0.001));
                    alpha = composed * (1.0 - smoothstep(0.91, 1.0, max(abs(p.x), abs(p.y))));
                }
                else
                {
                    float frontBevel = saturate(1.0 - abs(p.y + 0.16));
                    float width = 0.38 * frontBevel + 0.053;
                    float edge = max(abs(p.x - 0.20 * p.y) - width, abs(p.y) - 0.93);
                    alpha = (1.0 - smoothstep(0.0, aa + 0.026, edge))
                        * (1.0 - smoothstep(0.19, 0.97, age));
                    float specular = smoothstep(-0.49, 0.19, p.x) * (1.0 - age);
                    color = lerp(_Ink.rgb, _Brass.rgb, 0.66 + p.y * 0.18);
                    color = lerp(color, _Flash.rgb, specular * 0.79);
                }

                return half4(color, alpha * _Opacity * input.timing.y);
            }
            ENDHLSL
        }
    }
}
