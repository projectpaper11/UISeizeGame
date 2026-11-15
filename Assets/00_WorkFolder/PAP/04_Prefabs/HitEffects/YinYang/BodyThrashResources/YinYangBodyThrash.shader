Shader "UISeize/YinYangBodyThrash"
{
    Properties
    {
        _Fracture("Impact Fracture", Float) = 0
        _Ink("Ink", Color) = (0.045, 0.055, 0.084, 1)
        _Pearl("Pearl", Color) = (0.78, 0.81, 0.78, 1)
        [HDR] _Gold("Gold", Color) = (1.61, 1.21, 0.59, 1)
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
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float _Fracture;
                float4 _Ink, _Pearl, _Gold;
            CBUFFER_END

            struct Attributes
            {
                float3 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            Varyings Vert(Attributes input)
            {
                UNITY_SETUP_INSTANCE_ID(input);
                Varyings output = (Varyings)0;
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
                output.positionCS = TransformObjectToHClip(input.positionOS);
                output.uv = input.uv;
                output.color = input.color;
                return output;
            }

            float BendAtBeat(float age)
            {
                // Four weight shifts, with the first two wider than the last two.
                return 1.03 * smoothstep(0.025, 0.17, age)
                    - 2.10 * smoothstep(0.17, 0.37, age)
                    + 1.89 * smoothstep(0.37, 0.59, age)
                    - 1.39 * smoothstep(0.59, 0.79, age)
                    + 0.57 * smoothstep(0.79, 0.98, age);
            }

            float BodyCenter(float height, float bend)
            {
                // The shoulders and lower body move in opposite directions.
                float spine = sin(height * 3.48 + 0.22);
                return bend * (0.37 * spine + 0.081 * height) + 0.07 * height;
            }

            float Pulse(float age, float beat)
            {
                float distanceFromBeat = age - beat;
                return smoothstep(-0.065, 0.0, distanceFromBeat)
                    * (1.0 - smoothstep(0.0, 0.088, distanceFromBeat));
            }

            float4 DrawBody(float2 quad, float age)
            {
                float bend = BendAtBeat(age);
                float height = quad.y / 0.75;
                float ends = 1.0 - smoothstep(0.77, 1.0, abs(height));
                float width = (0.045 + 0.185 * pow(saturate(1.0 - height * height), 0.70))
                    * (1.0 + 0.085 * bend * height);
                float center = BodyCenter(height, bend);
                float offset = quad.x - center;
                float across = offset / max(width, 0.001);
                float aa = clamp(fwidth(offset), 0.002, 0.023);
                float ridges = pow(saturate(0.5 + 0.5 * cos(height * 43.0)), 4.0);
                float outside = abs(offset) - width - 0.035 * ridges * ends * step(0.0, offset);
                float silhouette = (1.0 - smoothstep(-aa, aa, outside)) * ends;

                float roll = smoothstep(-0.36, 0.36, across + 0.32 * bend * height);
                float3 bodyColor = lerp(_Ink.rgb, _Pearl.rgb, roll * 0.83);
                float scaleRow = abs(sin(height * 16.4 + abs(across) * 1.9));
                float scaleCut = 1.0 - smoothstep(0.055, 0.26, scaleRow);
                bodyColor *= 1.0 - 0.38 * scaleCut;
                float rim = 1.0 - smoothstep(0.012, 0.036 + aa, abs(outside + 0.016));
                bodyColor = lerp(bodyColor, _Gold.rgb, rim * 0.61);

                float earlierBend = BendAtBeat(max(0.0, age - 0.067));
                float echoOffset = abs(quad.x - BodyCenter(height, earlierBend)) - width * 0.83;
                float speed = saturate(abs(bend - earlierBend) * 2.8);
                float echo = (1.0 - smoothstep(-aa, aa, echoOffset)) * ends * speed * 0.32;

                // Short creases flare where the body stops and reverses.
                float rightBeat = max(Pulse(age, 0.17), Pulse(age, 0.59));
                float leftBeat = max(Pulse(age, 0.37), Pulse(age, 0.79));
                float sidePulse = lerp(leftBeat, rightBeat, step(0.0, quad.x));
                float creaseX = abs(quad.x) - 0.40;
                float creaseY = quad.y + 0.055;
                float crease = 1.0 - smoothstep(0.23, 1.0,
                    abs(creaseX) / 0.35 + abs(creaseY - 0.24 * creaseX) / 0.060);
                float flash = crease * sidePulse * 0.78;
                float baseAlpha = silhouette + echo * (1.0 - silhouette);
                float3 baseColor = bodyColor * silhouette
                    + lerp(_Ink.rgb, _Pearl.rgb, 0.54) * echo * (1.0 - silhouette);
                float alpha = baseAlpha * (1.0 - flash) + flash;
                float3 color = (baseColor * (1.0 - flash) + _Gold.rgb * flash) / max(alpha, 0.0001);
                float envelope = smoothstep(0.01, 0.10, age) * (1.0 - smoothstep(0.82, 1.0, age));
                return float4(color, alpha * envelope);
            }

            float4 DrawFracture(float2 quad, float age)
            {
                float radius = length(quad);
                float angle = atan2(quad.y, quad.x + 0.00001);
                float outward = smoothstep(0.0, 0.52, age);
                float jaggedAngle = angle + 0.13 * sin(radius * 32.0) + 0.095 * sin(radius * 54.0 + angle * 2.0);
                float branch = abs(sin(jaggedAngle * 3.0 + 0.7));
                float branchReach = 0.42 + 0.25 * sin(angle * 2.0 + 0.54);
                float endMask = 1.0 - smoothstep(branchReach * 0.75, branchReach,
                    radius / max(outward, 0.10));
                float width = lerp(0.38, 0.10, smoothstep(0.03, 0.64, radius));
                float fissure = (1.0 - smoothstep(width * 0.55, width, branch)) * endMask;
                float darkEdge = (1.0 - smoothstep(width, width + 0.20, branch)) * endMask;
                float core = 1.0 - smoothstep(0.05, 0.28, radius / lerp(0.85, 0.35, outward));
                float alpha = max(fissure, max(darkEdge * 0.76, core));
                float3 color = lerp(_Ink.rgb, _Gold.rgb, max(fissure * 0.88, core));
                return float4(color, alpha * smoothstep(0.0, 0.065, age) * (1.0 - smoothstep(0.34, 1.0, age)));
            }

            float4 Frag(Varyings input) : SV_Target
            {
                float age = saturate(input.color.r);
                float2 quad = input.uv * 2.0 - 1.0;
                float4 result = (_Fracture > 0.5) ? DrawFracture(quad, age) : DrawBody(quad, age);
                float frame = 1.0 - smoothstep(0.91, 1.0, max(abs(quad.x), abs(quad.y)));
                result.a *= input.color.a * frame;
                return result;
            }
            ENDHLSL
        }
    }
}
