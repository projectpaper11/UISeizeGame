Shader "UISeize/BloodDemon"
{
 Properties
 {
  _MainTex("Texture",2D)="white"{}
  _Tint("Tint",Color)=(1,1,1,1)
  [HDR] _EmissionColor("Emission Color",Color)=(0,0,0,1)
  _EmissionStrength("Emission Strength",Float)=0
  [Enum(UnityEngine.Rendering.BlendMode)] _DstBlend("Destination Blend",Float)=10
 }
 SubShader
 {
  Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" }
  Blend SrcAlpha [_DstBlend]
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
   half4 _EmissionColor;
   float _EmissionStrength;
   CBUFFER_END
   struct A {float4 p:POSITION;float2 uv:TEXCOORD0;half4 color:COLOR;};
   struct V {float4 p:SV_POSITION;float2 uv:TEXCOORD0;half4 color:COLOR;};
   V vert(A v){V o;o.p=TransformObjectToHClip(v.p.xyz);o.uv=v.uv;o.color=v.color;return o;}
   half4 frag(V i):SV_Target
   {
    half4 tex=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,i.uv);
    half4 c=tex*_Tint*i.color;
    // HDR light along wet highlights and crystal facets; dark coagulated blood stays readable.
    half hot=saturate((tex.g-0.04h)*4.0h);
    c.rgb+=_EmissionColor.rgb*_EmissionStrength*hot*i.color.rgb;
    return c;
   }
   ENDHLSL
  }
 }
}
