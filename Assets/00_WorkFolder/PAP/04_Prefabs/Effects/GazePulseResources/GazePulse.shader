Shader "UISeize/GazePulse"
{
 Properties
 {
  _MainTex("Telescreen Source",2D)="black"{}
  _SourceRegion("Eye Region (XY start, ZW size)",Vector)=(0.29,0.34,0.40,0.42)
  [HDR] _EmissionColor("Eye Emission",Color)=(4,0.04,0.08,1)
  _EmissionStrength("Emission Strength",Float)=1
  _Blur("Glow Softness",Range(0,0.02))=0
  _BaseColor("Eye Body Color",Color)=(0.62,0.16,0.20,1)
  _SolidBody("Solid Eye Body",Range(0,1))=0
  [HideInInspector] _DstBlend("Destination Blend",Float)=1
  [HideInInspector] _RendererColor("Renderer Color",Color)=(1,1,1,1)
 }
 SubShader
 {
  Tags {"RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent"}
  // Core uses premultiplied alpha; echoes keep additive blending.
  Blend One [_DstBlend]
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
   TEXTURE2D(_MainTex);SAMPLER(sampler_MainTex);
   CBUFFER_START(UnityPerMaterial)
   float4 _SourceRegion;
   half4 _EmissionColor;
   half4 _BaseColor;
   float _SolidBody;
   float _EmissionStrength;
   float _Blur;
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
   half4 frag(Varyings i):SV_Target
   {
    float2 uv=_SourceRegion.xy+i.uv*_SourceRegion.zw;
    half3 c=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,uv).rgb;
    if(_Blur>0.00001)
    {
     float2 offset=_SourceRegion.zw*_Blur;c*=0.4h;
     c+=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,uv+float2(offset.x,0)).rgb*0.15h;
     c+=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,uv-float2(offset.x,0)).rgb*0.15h;
     c+=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,uv+float2(0,offset.y)).rgb*0.15h;
     c+=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,uv-float2(0,offset.y)).rgb*0.15h;
    }
    half glyph=saturate((c.r-max(c.g,c.b)*1.6h-0.008h)*3.0h);
    half alpha=saturate(i.color.a);
    half energy=glyph*pow(alpha,1.4h);
    // Keep the original eye cutout, with opaque strokes and soft antialiased edges.
    half bodyMask=smoothstep(0.02h,0.50h,glyph);
    half coverage=lerp(glyph,bodyMask,_SolidBody)*alpha;
    half3 bodyColor=_BaseColor.rgb*i.color.rgb*bodyMask*alpha*_SolidBody;
    half3 emittedColor=_EmissionColor.rgb*_EmissionStrength*c.r*i.color.rgb*energy;
    return half4(bodyColor+emittedColor,coverage);
   }
   ENDHLSL
  }
 }
}