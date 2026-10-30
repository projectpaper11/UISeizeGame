Shader "UISeize/PhoenixFeather"
{
    Properties { _MainTex("Texture",2D)="white"{} _Tint("Tint",Color)=(1,1,1,1) }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" }
        Blend SrcAlpha One
        Cull Off
        ZWrite Off
        Pass
        {
            Tags { "LightMode"="SRPDefaultUnlit" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_MainTex);SAMPLER(sampler_MainTex);
            CBUFFER_START(UnityPerMaterial)
            half4 _Tint;
            CBUFFER_END
            struct A { float4 p:POSITION;float2 uv:TEXCOORD0;half4 color:COLOR; };
            struct V { float4 p:SV_POSITION;float2 uv:TEXCOORD0;half4 color:COLOR; };
            V vert(A v){V o;o.p=TransformObjectToHClip(v.p.xyz);o.uv=v.uv;o.color=v.color;return o;}
            half4 frag(V i):SV_Target {return SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,i.uv)*_Tint*i.color;}
            ENDHLSL
        }
    }
}
