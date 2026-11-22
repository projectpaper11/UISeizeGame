Shader "UISeize/FixString"
{
    Properties
    {
        [Enum(Stitch,0,Fleck,1)] _Mode ("Layer", Float) = 0
        _Opacity ("Opacity", Range(0, 1)) = 1
        _Ink ("Ink", Color) = (0.09, 0.07, 0.09, 1)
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
                half4 _Ink, _Tint, _Accent;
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


            float SeamY(float x)
            {
                return -0.26 * x + 0.07 * sin(x * 3.7);
            }

            float2 Eyelet(int index, float tension)
            {
                float x = -0.74 + index * 0.19;
                float side = index % 2 == 0 ? 1.0 : -1.0;
                return float2(x, SeamY(x) + side * lerp(0.27, 0.17, tension));
            }

            float Stroke(float2 p, float2 start, float2 end, float width, float aa)
            {
                float2 axis = end - start;
                float along = saturate(dot(p - start, axis) / max(dot(axis, axis), 0.00001));
                return 1.0 - smoothstep(width, width + aa, length(p - start - axis * along));
            }

            float Glint(float2 p, float radius)
            {
                float2 ray = abs(p);
                float x = ray.x / radius;
                float y = ray.y / radius;
                return 1.0 - smoothstep(0.14, 1.0, min(x + y * 5.0, y + x * 5.0));
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float2 p = input.uv * 2.0 - 1.0;
                float age = saturate(input.timing.x);
                float aa = clamp(fwidth(p.x) * 0.7, 0.005, 0.035);
                float alpha;
                half3 color;

                if (_Mode < 0.5)
                {
                    float advance = 8.0 * saturate(age / 0.46);
                    float tension = smoothstep(0.48, 0.70, age);
                    float thread = 0.0;
                    float edge = 0.0;
                    float pin = 0.0;
                    float needle = 0.0;

                    [unroll]
                    for (int i = 0; i < 8; ++i)
                    {
                        float2 from = Eyelet(i, tension);
                        float2 to = Eyelet(i + 1, tension);
                        float progress = saturate(advance - i);
                        float2 rightNow = lerp(from, to, progress);
                        float visible = smoothstep(0.0, 0.10, progress);
                        // Alternate the front stitches and their finer return threads.
                        float width = i % 2 == 0 ? 0.022 : 0.012;
                        float shade = i % 2 == 0 ? 1.0 : 0.53;
                        thread = max(thread, Stroke(p, from, rightNow, width, aa) * visible * shade);
                        edge = max(edge, Stroke(p, from, rightNow, width + 0.016, aa) * visible);

                        float pinTime = age - (i + 1.0) * (0.46 / 8.0);
                        float contact = smoothstep(-0.019, 0.007, pinTime)
                            * (1.0 - smoothstep(0.01, 0.068, pinTime));
                        pin = max(pin, Glint(p - to, i % 2 == 0 ? 0.085 : 0.12) * contact);

                        float active = step(i, advance) * (1.0 - step(i + 1.0, advance));
                        float2 shaft = normalize(to - from);
                        needle = max(needle, active * Stroke(p, rightNow - shaft * 0.11,
                            rightNow + shaft * 0.070, 0.010, aa));
                    }

                    // Two little thread loops cinch together at the last entry point.
                    float2 knot = Eyelet(8, tension);
                    float2 q = p - knot;
                    float draw = smoothstep(0.47, 0.60, age);
                    float loopWidth = lerp(0.096, 0.050, tension);
                    float2 loop = float2((abs(q.x) - loopWidth * 0.57) / loopWidth,
                        (q.y - q.x * 0.32) / lerp(0.065, 0.041, tension));
                    float knotInk = (1.0 - smoothstep(0.13, 0.25, abs(length(loop) - 0.73))) * draw;
                    thread = max(thread, knotInk);
                    pin = max(pin, Glint(q, 0.18) * smoothstep(0.58, 0.64, age)
                        * (1.0 - smoothstep(0.66, 0.81, age)));

                    float top = max(max(thread, pin), needle);
                    alpha = max(top, edge * 0.59) * (1.0 - smoothstep(0.70, 0.99, age));
                    color = lerp(_Ink.rgb, _Tint.rgb, saturate(top * 1.12));
                    color = lerp(color, _Accent.rgb, max(pin, needle) * 0.82);
                }
                else
                {
                    float width = 0.32 * saturate(1.0 - abs(p.y));
                    float facet = 1.0 - smoothstep(width, width + aa, abs(p.x - p.y * 0.17));
                    alpha = facet * (1.0 - smoothstep(0.1, 0.95, age));
                    color = lerp(_Tint.rgb, _Accent.rgb, 1.0 - age);
                }

                return half4(color, alpha * _Opacity * input.timing.y);
            }
            ENDHLSL
        }
    }
}
