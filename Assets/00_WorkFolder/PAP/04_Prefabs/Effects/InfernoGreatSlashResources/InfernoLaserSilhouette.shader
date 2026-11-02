Shader "UISeize/InfernoLaserSilhouette"
{
 Properties
 {
  _MainTex("Silhouette Alpha Only",2D)="white"{}
  [HDR] _EmissionColor("Solid Orange Light",Color)=(2.5,0.50,0.025,1)
  _ShapeMode("0 Sword Silhouette 1 Trail Ribbon",Float)=0
  _Opacity("Opacity",Range(0,1))=1
  _Blur("Silhouette Softness",Range(0,0.02))=0
  _SoftEdge("Ribbon Softness",Range(0,1))=0
  _UseSpriteColor("Sprite Renderer",Float)=1
  [Enum(UnityEngine.Rendering.BlendMode)] _DstBlend("Destination Blend",Float)=10
 }
 SubShader
 {
  Tags {"RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent"}
  Blend One [_DstBlend]
  Cull Off
  ZWrite Off
  Pass
  {
   Tags {"LightMode"="SRPDefaultUnlit"}
   HLSLPROGRAM
   #pragma target 3.0
   #pragma vertex vert
   #pragma fragment frag
   #pragma multi_compile_instancing
   #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/Core2D.hlsl"
   TEXTURE2D(_MainTex);SAMPLER(sampler_MainTex);
   CBUFFER_START(UnityPerMaterial)
   half4 _EmissionColor;
   float _ShapeMode;
   float _Opacity;
   float _Blur;
   float _SoftEdge;
   float _UseSpriteColor;
   CBUFFER_END
   struct Attributes {COMMON_2D_INPUTS half4 color:COLOR;};
   struct Varyings {COMMON_2D_OUTPUTS half4 color:COLOR;};
   Varyings vert(Attributes v)
   {
    UNITY_SETUP_INSTANCE_ID(v);
    SetUpSpriteInstanceProperties();
    Varyings o=(Varyings)0;
    UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
    if(_UseSpriteColor>0.5)
    {
     v.positionOS=UnityFlipSprite(v.positionOS,unity_SpriteProps.xy);
     v.color*=unity_SpriteColor;
    }
    o.positionCS=TransformObjectToHClip(v.positionOS);
    o.uv=v.uv;
    o.color=v.color;
    return o;
   }
   half SilhouetteMask(float2 uv)
   {
    // Source RGB is deliberately never sampled: no metal, etching, shading or texture.
    return smoothstep(0.50h,0.85h,SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,uv).a);
   }
   half4 frag(Varyings i):SV_Target
   {
    half coverage;
    if(_ShapeMode<0.5)
    {
     coverage=SilhouetteMask(i.uv);
     if(_Blur>0.00001)
     {
      float2 d=float2(_Blur,_Blur);
      coverage*=0.4h;
      coverage+=SilhouetteMask(i.uv+float2(d.x,0))*0.15h;
      coverage+=SilhouetteMask(i.uv-float2(d.x,0))*0.15h;
      coverage+=SilhouetteMask(i.uv+float2(0,d.y))*0.15h;
      coverage+=SilhouetteMask(i.uv-float2(0,d.y))*0.15h;
     }
    }
    else
    {
     float across=abs(i.uv.y*2-1);
     float solidRibbon=1-smoothstep(0.30,0.84,across);
     float softRibbon=exp2(-across*across*4);
     float ends=smoothstep(0,0.025,i.uv.x)*(1-smoothstep(0.95,1,i.uv.x));
     coverage=lerp(solidRibbon,softRibbon,_SoftEdge)*ends;
    }
    half alpha=saturate(coverage*i.color.a*_Opacity);
    return half4(_EmissionColor.rgb*i.color.rgb*alpha,alpha);
   }
   ENDHLSL
  }
 }
}