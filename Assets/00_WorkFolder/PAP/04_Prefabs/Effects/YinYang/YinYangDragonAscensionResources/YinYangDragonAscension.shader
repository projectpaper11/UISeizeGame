Shader "UISeize/YinYangDragonAscension"
{
    Properties
    {
        _MainTex("Dragon Ink", 2D) = "white" {}
        [HDR] _Rim("Ink Rim", Color) = (1.65, 1.38, 0.81, 1)
        [HDR] _Streak("Speed Streak", Color) = (1.43, 1.20, 0.83, 1)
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

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            CBUFFER_START(UnityPerMaterial)
                float4 _Rim, _Streak;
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

            float HeadHeight(float age)
            {
                // Pass through all three impact positions before the tail clears the camera.
                return -4.974 + age * (7.795 + 13.483 * age) + 10.5 * smoothstep(0.57, 1.0, age);
            }

            // Center the quad over the whole brush texture, below the head pivot.
            static const float DragonCenterY = -4.692;

            Varyings Vert(Attributes input)
            {
                UNITY_SETUP_INSTANCE_ID(input);
                Varyings output = (Varyings)0;
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
                // Move the entire billboard with the dragon through the screen.
                float headHeight = HeadHeight(saturate(input.color.r));
                float3 worldPosition = TransformObjectToWorld(input.positionOS);
                worldPosition.y += headHeight + DragonCenterY;
                output.positionCS = TransformWorldToHClip(worldPosition);
                output.uv = input.uv;
                output.color = input.color;
                return output;
            }

            float4 SampleDragon(float2 uv)
            {
                float inside = step(0.0, uv.x) * step(uv.x, 1.0) * step(0.0, uv.y) * step(uv.y, 1.0);
                float4 ink = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, saturate(uv));
                ink.a *= inside;
                return ink;
            }

            float4 Frag(Varyings input) : SV_Target
            {
                // The particle's red color channel is normalized age.
                float age = saturate(input.color.r);
                float2 artPosition = (input.uv - 0.5) * 14.0 + float2(0.0, DragonCenterY);
                const float2 drawingSize = float2(9.2, 13.8);
                const float2 headPivot = float2(0.50, 0.84);
                float dragonY = HeadHeight(age);
                float2 dragonUV = headPivot + artPosition / drawingSize;
                float4 dragon = SampleDragon(dragonUV);
                float ink = dragon.a;
                float2 rimStep = float2(0.0045, 0.0042);
                float rim = max(max(SampleDragon(dragonUV + float2(rimStep.x, 0.0)).a, SampleDragon(dragonUV - float2(rimStep.x, 0.0)).a),
                    max(SampleDragon(dragonUV + float2(0.0, rimStep.y)).a, SampleDragon(dragonUV - float2(0.0, rimStep.y)).a));
                float hornSide = 1.0 - smoothstep(0.435, 0.451, dragonUV.x);
                float hornHeight = smoothstep(0.572, 0.600, dragonUV.y) * (1.0 - smoothstep(0.802, 0.825, dragonUV.y));
                float contour = saturate(rim - ink) * (1.0 - hornSide * hornHeight);
                float highlight = saturate(ink - SampleDragon(dragonUV + rimStep).a) * 0.31;
                float fade = smoothstep(0.02, 0.15, age);
                float mainAlpha = max(ink, contour * 0.92) * fade;
                float inkTone = dot(dragon.rgb, float3(0.2126, 0.7152, 0.0722));
                float3 originalPalette = lerp(float3(0.021, 0.022, 0.033), float3(0.94, 0.93, 0.89), inkTone);
                float3 mainColor = lerp(originalPalette, _Rim.rgb,
                    saturate(0.66 * contour / max(rim, 0.001) + 0.7 * highlight));

                float echoY = HeadHeight(max(0.0, age - 0.070));
                float echo = SampleDragon(headPivot + (artPosition + float2(0.0, dragonY - echoY)) / drawingSize).a;
                echo *= 0.35 * smoothstep(0.08, 0.32, age) * (1.0 - smoothstep(0.68, 0.99, age));

                float relativeY = artPosition.y;
                float drag = smoothstep(-9.4, -5.2, relativeY) * (1.0 - smoothstep(-0.65, 1.4, relativeY));
                float x = artPosition.x;
                float leftStreak = (1.0 - smoothstep(0.035, 0.12, abs(x + 2.15 + relativeY * 0.10)))
                    * (0.23 + 0.77 * smoothstep(-0.20, 0.68, sin(relativeY * 1.24 + age * 28.0)));
                float rightStreak = (1.0 - smoothstep(0.055, 0.15, abs(x - 2.50 - relativeY * 0.12)))
                    * smoothstep(0.02, 0.74, cos(relativeY * 1.30 + age * 24.0));
                float coreStreak = (1.0 - smoothstep(0.06, 0.35, abs(x + relativeY * 0.051))) * 0.49;
                float streak = max(coreStreak, max(leftStreak, rightStreak)) * drag
                    * smoothstep(0.10, 0.32, age) * (1.0 - smoothstep(0.62, 0.97, age));

                float trailEdge = 1.0 - smoothstep(0.40, 0.50, abs(input.uv.y - 0.5));
                echo *= trailEdge;
                streak *= trailEdge;
                float echoVisible = echo * (1.0 - streak);
                float trailAlpha = echoVisible + streak;
                float alpha = mainAlpha + trailAlpha * (1.0 - mainAlpha);
                float3 trailColor = float3(0.16, 0.18, 0.21) * echoVisible + _Streak.rgb * streak;
                float3 rgb = (mainColor * mainAlpha + trailColor * (1.0 - mainAlpha)) / max(alpha, 0.0001);
                return float4(rgb, alpha * input.color.a);
            }
            ENDHLSL
        }
    }
}
