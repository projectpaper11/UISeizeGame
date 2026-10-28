Shader "UISeize/ThunderDrawDown"
{
    Properties
    {
        _MainTex("Lightning",2D)="white"{}
        _Reveal("Draw top to bottom",Range(0,1))=1
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" }
        Blend SrcAlpha One
        Cull Off
        ZWrite Off
        ZTest LEqual
        Pass
        {
            Tags { "LightMode"="SRPDefaultUnlit" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
            CBUFFER_START(UnityPerMaterial)
            float _Reveal;
            CBUFFER_END
            struct Attributes { float4 positionOS:POSITION; float2 uv:TEXCOORD0; half4 color:COLOR; };
            struct Varyings { float4 positionCS:SV_POSITION; float2 uv:TEXCOORD0; half4 color:COLOR; };
            Varyings vert(Attributes v) { Varyings o; o.positionCS=TransformObjectToHClip(v.positionOS.xyz); o.uv=v.uv; o.color=v.color; return o; }
            half4 frag(Varyings i):SV_Target
            {
                half4 c=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,i.uv)*i.color;
                float edge=1.025-_Reveal*1.05;
                float mask=smoothstep(edge-.012,edge+.012,i.uv.y);
                float head=saturate(1-abs(i.uv.y-edge)/.03)*step(.001,_Reveal)*(1-step(.999,_Reveal));
                c.rgb=lerp(c.rgb,half3(1,1,1),head*.7);
                c.a*=mask;
                return c;
            }
            ENDHLSL
        }
    }
}
