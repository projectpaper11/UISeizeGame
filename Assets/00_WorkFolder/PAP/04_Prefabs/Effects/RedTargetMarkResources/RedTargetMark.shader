Shader "UISeize/RedTargetMark"
{
 Properties
 {
  _MainTex("Target Mask",2D)="black"{}
  [HDR] _EmissionColor("Crimson Emission",Color)=(3,0.02,0.05,1)
  _EmissionStrength("Emission Strength",Float)=1
  _Blur("Soft Glow",Range(0,0.02))=0
  _Layer("0 Target, 1 Shock Ring",Float)=0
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
   #pragma multi_compile_instancing
   #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/Core2D.hlsl"
   TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
   CBUFFER_START(UnityPerMaterial)
    half4 _EmissionColor;
    float _EmissionStrength;
    float _Blur;
    float _Layer;
   CBUFFER_END
   struct Attributes {COMMON_2D_INPUTS half4 color:COLOR;};
   struct Varyings {COMMON_2D_OUTPUTS half4 color:COLOR;};
   Varyings vert(Attributes v)
   {
    UNITY_SETUP_INSTANCE_ID(v);
    SetUpSpriteInstanceProperties();
    Varyings o=(Varyings)0;
    UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
    v.positionOS=UnityFlipSprite(v.positionOS,unity_SpriteProps.xy);
    o.positionCS=TransformObjectToHClip(v.positionOS);
    o.uv=v.uv;
    o.color=v.color*unity_SpriteColor;
    return o;
   }
   half Mask(float2 uv)
   {
    half4 c=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,uv);
    return saturate((c.r-max(c.g,c.b)*1.15h-0.015h)*2.1h)*c.a;
   }
   half4 frag(Varyings i):SV_Target
   {
    half glyph;
    if(_Layer>0.5)
    {
     float2 p=i.uv-0.5;
     float r=length(p);
     float aa=max(fwidth(r),0.0008);
     float d=abs(r-0.32);
     float ring=1-smoothstep(0.006,0.006+aa,d);
     float halo=exp2(-d*d*2800)*0.24;
     float2 ap=abs(p);
     float tick=step(0.35,max(ap.x,ap.y))*step(max(ap.x,ap.y),0.43)*(1-smoothstep(0.005,0.005+aa,min(ap.x,ap.y)));
     glyph=saturate(ring+halo+tick);
    }
    else
    {
     glyph=Mask(i.uv);
     if(_Blur>0.00001)
     {
      float2 b=float2(_Blur,0);
      glyph=glyph*0.30h+(Mask(i.uv+b)+Mask(i.uv-b)+Mask(i.uv+b.yx)+Mask(i.uv-b.yx))*0.175h;
     }
    }
    half alpha=saturate(i.color.a);
    half energy=glyph*pow(alpha,1.3h);
    return half4(_EmissionColor.rgb*_EmissionStrength*i.color.rgb*energy,glyph*alpha);
   }
   ENDHLSL
  }
 }
}