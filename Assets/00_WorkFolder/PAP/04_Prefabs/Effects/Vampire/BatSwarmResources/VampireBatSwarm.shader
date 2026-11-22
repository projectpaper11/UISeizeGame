Shader "UISeize/VampireBatSwarm"
{
    Properties
    {
        _BrushTex("Impact brush texture", 2D) = "white" {}
        _Mode("0 Flight, 1 Bat, 2 Brush Impact", Float) = 0
        [HDR] _Crimson("Blood light", Color) = (1.50, 0.075, 0.20, 1)
        _Ink("Bat shadow", Color) = (0.035, 0.012, 0.043, 1)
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

            TEXTURE2D(_BrushTex);
            SAMPLER(sampler_BrushTex);
            CBUFFER_START(UnityPerMaterial)
                float _Mode;
                float4 _Crimson, _Ink;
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

            float2 BatMask(float2 localPosition, float phase)
            {
                float flap = sin(phase);
                float spread = lerp(0.57, 1.0, 0.5 + 0.5 * cos(phase));
                float wingX = abs(localPosition.x) / spread;
                float wingY = localPosition.y - wingX * flap * 0.29;
                float s = saturate(wingX);
                float top = lerp(0.19, 0.41, s) + 0.12 * sin(s * 3.14159);
                float edgeScallop = pow(abs(sin((s + 0.06) * 9.45)), 0.72);
                float bottom = lerp(-0.21, 0.41, s) + (1.0 - s) * 0.23 * edgeScallop;
                float wings = max(max(wingY - top, bottom - wingY), wingX - 1.0);
                float torso = length((localPosition + float2(0.0, 0.028)) / float2(0.19, 0.36)) * 0.19 - 0.19;
                float earWidth = (0.45 - localPosition.y) * 0.37;
                float ears = max(abs(abs(localPosition.x) - 0.113) - earWidth, max(0.17 - localPosition.y, localPosition.y - 0.45));
                float distanceToBat = min(wings, min(torso, ears));
                float aa = clamp(fwidth(distanceToBat), 0.009, 0.065);
                float fill = 1.0 - smoothstep(-aa, aa, distanceToBat);
                float rim = 1.0 - smoothstep(0.018, 0.033 + aa, abs(distanceToBat));
                float eyes = 1.0 - smoothstep(0.0, 0.043, length(float2(abs(localPosition.x) - 0.075, localPosition.y - 0.16)));
                return float2(max(fill, 0.84 * rim), max(0.7 * rim, eyes));
            }

            float2 FlockBat(float2 quad, float time, float2 anchor, float size, float seed)
            {
                float stride = time * (3.6 + frac(seed) * 2.4) + seed;
                float2 drift = float2(sin(stride), cos(stride * 1.28)) * float2(0.063, 0.075);
                return BatMask((quad - anchor - drift) / size, time * (29.0 + frac(seed * 2.7) * 14.0) + seed * 8.2);
            }

            float4 DrawFlight(float2 quad, float time)
            {
                float2 bats = FlockBat(quad, time, float2(0.03, 0.63), 0.245, 0.7);
                bats = max(bats, FlockBat(quad, time, float2(-0.29, 0.38), 0.182, 1.2));
                bats = max(bats, FlockBat(quad, time, float2(0.32, 0.32), 0.185, 2.4));
                bats = max(bats, FlockBat(quad, time, float2(-0.48, 0.08), 0.141, 3.5));
                bats = max(bats, FlockBat(quad, time, float2(0.04, 0.17), 0.215, 4.2));
                bats = max(bats, FlockBat(quad, time, float2(0.53, 0.02), 0.147, 5.6));
                bats = max(bats, FlockBat(quad, time, float2(-0.24, -0.20), 0.166, 6.0));
                bats = max(bats, FlockBat(quad, time, float2(0.28, -0.27), 0.154, 7.8));
                bats = max(bats, FlockBat(quad, time, float2(-0.42, -0.49), 0.127, 8.5));
                bats = max(bats, FlockBat(quad, time, float2(0.06, -0.51), 0.141, 9.4));
                bats = max(bats, FlockBat(quad, time, float2(0.38, -0.62), 0.108, 10.6));

                float heightFade = smoothstep(-0.97, -0.55, quad.y) * (1.0 - smoothstep(0.24, 0.80, quad.y));
                float x = quad.x + 0.11 * sin(quad.y * 6.6 + time * 12.0);
                float body = exp2(-18.0 * x * x) * heightFade * 0.39;
                float fray = 0.5 + 0.5 * sin(quad.y * 31.0 - time * 27.0);
                float streak = (1.0 - smoothstep(0.012, 0.045, abs(abs(x) - 0.27))) * fray * heightFade * 0.68;
                float trail = max(body, streak) * (1.0 - bats.x);
                float alpha = bats.x + trail;
                float3 batColor = lerp(_Ink.rgb, _Crimson.rgb, bats.y * 0.86);
                float3 trailColor = lerp(_Ink.rgb * 2.3, _Crimson.rgb, fray * 0.56);
                return float4((batColor * bats.x + trailColor * trail) / max(alpha, 0.0001), alpha);
            }

            float4 Frag(Varyings input) : SV_Target
            {
                float2 quad = input.uv * 2.0 - 1.0;
                float4 effect;
                if (_Mode > 1.5)
                {
                    float4 brush = SAMPLE_TEXTURE2D(_BrushTex, sampler_BrushTex, input.uv);
                    float brightness = smoothstep(0.022, 0.82, brush.r);
                    effect = float4(lerp(_Ink.rgb, _Crimson.rgb, brightness), brush.a);
                }
                else if (_Mode > 0.5)
                {
                    float2 bat = BatMask(quad * 1.19, _Time.y * 40.0 + input.color.r * 8.0);
                    effect = float4(lerp(_Ink.rgb, _Crimson.rgb, bat.y), bat.x);
                }
                else
                {
                    effect = DrawFlight(quad, _Time.y);
                }
                effect.a *= input.color.a;
                return effect;
            }
            ENDHLSL
        }
    }
}
