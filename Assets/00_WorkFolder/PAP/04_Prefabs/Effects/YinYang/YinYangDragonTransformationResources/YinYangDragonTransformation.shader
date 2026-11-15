Shader "UISeize/YinYangDragonTransformation"
{
    Properties
    {
        _InkColor("Ink Mist", Color) = (0.095, 0.105, 0.135, 1)
        _PearlColor("Pearl Mist", Color) = (0.82, 0.84, 0.80, 1)
        [HDR] _BeamColor("Reveal Beam", Color) = (1.65, 1.46, 1.06, 1)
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
                float4 _InkColor, _PearlColor, _BeamColor;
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

            float4 Frag(Varyings input) : SV_Target
            {
                // The particle's red vertex channel carries normalized age.
                float age = saturate(input.color.r);
                float2 quad = input.uv * 2.0 - 1.0;
                float gather = smoothstep(0.0, 0.26, age);
                float reveal = smoothstep(0.49, 0.75, age);
                float mistFade = 1.0 - smoothstep(0.59, 1.0, age);

                // Split the mask at the beam and carry the two halves outward.
                float side = sign(quad.x);
                float spread = 0.58 * reveal;
                float2 cloudUV = float2(quad.x - side * spread, quad.y);
                cloudUV /= lerp(float2(0.27, 0.39), float2(1.0, 1.0), gather);
                float2 cloudBounds = cloudUV / float2(0.78, 0.82);
                float2 squared = cloudBounds * cloudBounds;
                float shell = dot(squared, squared);
                float angle = atan2(cloudUV.y, cloudUV.x + 0.00001);
                float radius = length(cloudUV);
                float fray = 0.11 * sin(11.0 * angle + radius * 9.0 - age * 11.0)
                           + 0.065 * sin(19.0 * angle - radius * 11.0 + age * 15.0);
                float cloud = 1.0 - smoothstep(0.77, 1.22, shell + fray * smoothstep(0.45, 0.94, shell));
                float opening = lerp(1.0, smoothstep(spread - 0.05, spread + 0.06, abs(quad.x)), smoothstep(0.0, 0.17, reveal));

                // The cloud interior stays solid while ink and pearl curl across its surface.
                float spiral = sin(2.0 * angle + 4.4 * radius - age * 7.2
                    + 0.37 * sin(cloudUV.y * 12.0 + cloudUV.x * 7.0));
                float wisps = sin(spiral * 5.0 + radius * 29.0 - age * 7.0);
                float pearl = smoothstep(-0.27, 0.20, spiral);
                float tone = saturate(0.12 + 0.70 * pearl + 0.10 * wisps + 0.13 * smoothstep(0.70, 1.07, shell));
                float3 mistColor = lerp(_InkColor.rgb, _PearlColor.rgb, tone);
                float mistAlpha = cloud * opening * mistFade * smoothstep(0.01, 0.11, age);

                float beamPulse = smoothstep(0.45, 0.51, age) * (1.0 - smoothstep(0.56, 0.73, age));
                float beamRise = smoothstep(0.45, 0.52, age);
                float beamTop = lerp(0.06, 0.97, beamRise);
                float beamLength = smoothstep(-0.75, -0.39, quad.y)
                    * (1.0 - smoothstep(beamTop - 0.12, beamTop, quad.y));
                float beamWidth = (0.032 + 0.025 * (1.0 - abs(quad.y))) * lerp(1.0, 0.43, reveal);
                float edgeNoise = 0.005 * sin(quad.y * 49.0 + age * 16.0);
                float distanceToBeam = abs(quad.x + edgeNoise);
                float core = 1.0 - smoothstep(beamWidth * 0.42, beamWidth, distanceToBeam);
                float glow = 1.0 - smoothstep(beamWidth, beamWidth + 0.13, distanceToBeam);
                float star = 1.0 - smoothstep(0.14, 1.0, abs(quad.x) / 0.26 + abs(quad.y) / 0.11);
                float beamAlpha = saturate(max(beamLength * max(core, glow * 0.46), star) * beamPulse);
                float3 beamColor = _BeamColor.rgb * (0.66 + 0.55 * max(core, star));

                float visibleMist = mistAlpha * (1.0 - beamAlpha);
                float border = 1.0 - smoothstep(0.91, 1.0, max(abs(quad.x), abs(quad.y)));
                float alpha = visibleMist + beamAlpha;
                float3 color = (mistColor * visibleMist + beamColor * beamAlpha) / max(alpha, 0.0001);
                return float4(color, alpha * border * input.color.a);
            }
            ENDHLSL
        }
    }
}
