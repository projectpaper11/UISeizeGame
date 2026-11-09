Shader "UISeize/SilverBladeSlash"
{
    Properties
    {
        _StartAngle("Start Angle", Float) = -76
        _EndAngle("End Angle", Float) = 73
        _Radius("Cut Radius", Float) = 0.66
        _BladeWidth("Blade Width", Float) = 0.16
        _SteelColor("Steel Shadow", Color) = (0.34, 0.42, 0.50, 1)
        [HDR] _EdgeColor("Cutting Edge", Color) = (1.10, 1.14, 1.18, 1)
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
            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/Core2D.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float _StartAngle, _EndAngle, _Radius, _BladeWidth;
                half4 _SteelColor, _EdgeColor;
            CBUFFER_END

            struct Attributes
            {
                COMMON_2D_INPUTS
                half4 color : COLOR;
            };

            struct Varyings
            {
                COMMON_2D_OUTPUTS
                half4 color : COLOR;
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

            half4 Frag(Varyings input) : SV_Target
            {
                // Color over Lifetime supplies normalized age in the red vertex channel.
                const float sweepEnd = 0.43;
                float age = saturate(input.color.r);
                float sweep = saturate(age / sweepEnd);
                float release = smoothstep(sweepEnd, 1.0, age);

                float2 point = input.uv * 2.0 - 1.0;
                float angle = atan2(point.x, point.y + 0.00001);
                float start = radians(_StartAngle);
                float end = radians(_EndAngle);
                float direction = sign(end - start);
                float head = lerp(start, end, sweep);
                float behind = (head - angle) * direction;

                // The tip draws the cut. Only a finite strip follows it and retreats on fade.
                float trailLength = lerp(1.95, 1.02, release);
                float written = min(abs(head - start), trailLength);
                float along = saturate(behind / trailLength);
                float taper = smoothstep(0.0, 0.15, along) * pow(1.0 - along, 1.25);
                float radius = _Radius * lerp(0.90, 1.0, smoothstep(0.0, 0.60, sweep))
                    + 0.065 * cos(angle) - 0.085 * along;
                float width = _BladeWidth * taper * lerp(1.0, 0.50, release);

                float offset = length(point) - radius;
                float outer = 0.26 * width;
                float inner = -0.74 * width;
                float aa = clamp(fwidth(offset), 0.002, 0.018);
                float edgeMask = smoothstep(inner - aa, inner + aa, offset)
                    * (1.0 - smoothstep(outer - aa, outer + aa, offset));
                float tipMask = smoothstep(0.0, 0.045, behind)
                    * smoothstep(0.0, 0.19, written - behind);
                float across = saturate((offset - inner) / max(width, 0.001));
                float bevel = smoothstep(0.30, 0.88, across);
                float frontGlint = (1.0 - smoothstep(0.07, 0.36, along)) * bevel;
                half3 rgb = lerp(_SteelColor.rgb, _EdgeColor.rgb, bevel);
                rgb += 0.15 * frontGlint * _EdgeColor.rgb;
                float alpha = edgeMask * tipMask * (1.0 - release) * input.color.a;
                return half4(rgb, alpha);
            }
            ENDHLSL
        }
    }
}
