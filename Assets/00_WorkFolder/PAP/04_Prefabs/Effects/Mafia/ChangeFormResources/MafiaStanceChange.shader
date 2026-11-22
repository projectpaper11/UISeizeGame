Shader "UISeize/MafiaStanceChange"
{
    Properties
    {
        [Enum(Wipe,0,Fleck,1)] _Mode ("Layer", Float) = 0
        _Opacity ("Opacity", Range(0, 1)) = 1
        _Ink ("Charcoal", Color) = (0.07, 0.055, 0.07, 1)
        _Red ("Muted Burgundy", Color) = (0.45, 0.17, 0.24, 1)
        [HDR] _Silver ("Silver Glint", Color) = (1.30, 1.18, 1.22, 1)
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
                half4 _Ink, _Red, _Silver;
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
                // Red carries the particle's linear age. Alpha controls overall visibility.
                output.timing = input.color.ra;
                return output;
            }

            float Pulse(float t, float start, float peak, float end)
            {
                return smoothstep(start, peak, t) * (1.0 - smoothstep(peak, end, t));
            }

            float BrushMask(float along, float across, float halfLength, float width, float aa)
            {
                float taper = saturate(1.0 - abs(along) / halfLength);
                float strokeWidth = width * taper * (0.61 + 0.39 * taper);
                float bristles = (0.58 + 0.42 * saturate(sin(along * 89.0) * 0.5 + 0.5));
                strokeWidth *= lerp(bristles, 1.0, taper);
                return (1.0 - smoothstep(strokeWidth, strokeWidth + aa, abs(across)))
                    * smoothstep(0.0, 0.15, taper);
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float2 p = input.uv * 2.0 - 1.0;
                float age = saturate(input.timing.x);
                float alpha;
                half3 color;

                if (_Mode < 0.5)
                {
                    // The dark strokes close briskly, then pull past each other into thin brush tails.
                    float2 plane = p * float2(1.18, 1.0);
                    float along = dot(plane, float2(0.93, 0.37));
                    float across = dot(plane, float2(-0.37, 0.93));
                    float close = 1.0 - pow(1.0 - smoothstep(0.0, 0.23, age), 3.0);
                    float release = smoothstep(0.23, 0.75, age);
                    float slide = 1.20 * (1.0 - close) - 0.78 * release;
                    float aa = clamp(fwidth(across) * 0.86, 0.004, 0.030);

                    float a = along - slide + 0.13;
                    float b = along + slide - 0.19;
                    float edgeA = across + 0.115 - a * 0.09 - 0.05 * abs(a);
                    float edgeB = across - 0.14 + b * 0.08 + 0.04 * abs(b);
                    float width = lerp(0.39, 0.08, release);
                    float inkA = BrushMask(a, edgeA, 1.16, width, aa);
                    float inkB = BrushMask(b, edgeB, 1.00, width * 0.76, aa);
                    float ink = max(inkA, inkB * 0.74);

                    float glintAge = Pulse(age, 0.13, 0.24, 0.48);
                    float turnGlint = BrushMask(along + 0.25 * release, across + along * 0.025,
                        1.23, 0.030, aa) * glintAge;
                    float redEdge = BrushMask(b + 0.03, edgeB - 0.15, 1.02, 0.037, aa)
                        * Pulse(age, 0.14, 0.31, 0.76);
                    float tail = BrushMask(a - 0.13, edgeA + 0.19, 0.96, 0.048, aa)
                        * Pulse(age, 0.20, 0.42, 0.86);

                    float body = max(ink * 0.93, tail * 0.72);
                    float outline = max(redEdge, turnGlint);
                    float screenEdge = 1.0 - smoothstep(0.88, 1.0, max(abs(p.x), abs(p.y)));
                    alpha = max(body, outline) * screenEdge * smoothstep(0.0, 0.08, age)
                        * (1.0 - smoothstep(0.55, 0.99, age));
                    color = lerp(_Ink.rgb, _Red.rgb, redEdge * 0.89);
                    color = lerp(color, _Silver.rgb, turnGlint);
                }
                else
                {
                    float skew = p.x - 0.17 * p.y;
                    float pointWidth = 0.28 * saturate(1.0 - abs(p.y));
                    float chip = 1.0 - smoothstep(pointWidth * 0.72, pointWidth + 0.035, abs(skew));
                    alpha = chip * smoothstep(0.0, 0.13, age) * (1.0 - smoothstep(0.16, 0.98, age));
                    color = lerp(_Red.rgb, _Silver.rgb, saturate(0.64 - p.y * 0.28 - age));
                }

                return half4(color, alpha * _Opacity * input.timing.y);
            }
            ENDHLSL
        }
    }
}
