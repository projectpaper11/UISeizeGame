Shader "UISeize/GazeImpactFlourish"
{
 Properties
 {
  [HDR] _EmissionColor("Emission",Color)=(4,0.05,0.12,1)
  _Mode("0 Razor Flash 1 Shard",Float)=0
  _Opacity("Opacity",Range(0,1))=1
 }
 SubShader
 {
  Tags {"RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent"}
  Blend One One
  Cull Off
  ZWrite Off
  Pass
  {
   Tags {"LightMode"="SRPDefaultUnlit"}
   HLSLPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
   CBUFFER_START(UnityPerMaterial)
   half4 _EmissionColor;
   float _Mode;
   float _Opacity;
   CBUFFER_END
   struct Attributes {float4 positionOS:POSITION;float2 uv:TEXCOORD0;half4 color:COLOR;};
   struct Varyings {float4 positionCS:SV_POSITION;float2 uv:TEXCOORD0;half4 color:COLOR;};
   Varyings vert(Attributes v)
   {
    Varyings o;
    o.positionCS=TransformObjectToHClip(v.positionOS.xyz);
    o.uv=v.uv;
    o.color=v.color;
    return o;
   }
   half4 frag(Varyings i):SV_Target
   {
    float2 p=i.uv*2-1;
    float shape;
    float core;
    if(_Mode<0.5)
    {
     float ends=pow(saturate(1-abs(p.x)),0.7);
     float width=max(0.012,ends*0.34);
     float flareBand=exp2(-pow(p.y/width,2)*4)*ends;
     float haze=exp2(-p.x*p.x*5-p.y*p.y*9)*0.23;
     shape=saturate(flareBand+haze);
     core=exp2(-pow(p.y/max(0.008,width*0.25),2)*3)*ends;
    }
    else
    {
     float diamond=abs(p.x)*1.05+abs(p.y);
     shape=1-smoothstep(0.72,1,diamond);
     core=(1-smoothstep(0.05,0.3,abs(p.x)))*saturate(1-abs(p.y));
    }
    half alpha=shape*i.color.a*_Opacity;
    half3 color=lerp(_EmissionColor.rgb,half3(5,2,2.3),core*0.8)*i.color.rgb;
    // Alpha scales HDR energy, so additive light also fades fully to black.
    return half4(color*alpha,alpha);
   }
   ENDHLSL
  }
 }
}