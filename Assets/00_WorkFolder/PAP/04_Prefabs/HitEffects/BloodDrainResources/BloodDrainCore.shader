Shader "UISeize/BloodDrainCore"
{
 Properties
 {
  [PerRendererData] _MainTex("Sprite Geometry Source",2D)="white"{}
  [HDR] _Tint("Tint",Color)=(1,1,1,1)
  [HDR] _EmissionColor("Core Emission",Color)=(4,0.15,0.45,1)
  _EmissionStrength("Emission Strength",Float)=1.1
 }
 SubShader
 {
  Tags {"RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" "CanUseSpriteAtlas"="False"}
  Blend SrcAlpha OneMinusSrcAlpha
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
   CBUFFER_START(UnityPerMaterial)
    half4 _Tint, _EmissionColor;
    float _EmissionStrength;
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
    float2 p=(i.uv-0.5)*2;
    float r=length(p);
    float angle=atan2(p.y,p.x);
    float phase=_Time.y*9;
    float ripple=0.41+0.035*sin(angle*7+phase)+0.018*sin(angle*13-phase);
    float rim=exp2(-pow((r-ripple)/0.055,2));
    float aura=exp2(-r*r*7.5);
    float heart=exp2(-r*r*85);
    float crossGlow=exp2(-abs(p.x)*35-abs(p.y)*5)+exp2(-abs(p.y)*40-abs(p.x)*7);
    float spokes=pow(saturate(sin(angle*9+0.25*sin(phase))),14)*exp2(-r*5)*smoothstep(0.1,0.22,r);
    float hot=heart*1.8+rim*0.75+crossGlow*0.28+spokes*0.7;
    half3 color=half3(0.32,0.004,0.035)+_EmissionColor.rgb*_EmissionStrength*hot;
    color+=half3(1.5,0.4,0.5)*heart;
    half alpha=saturate(aura*0.55+rim*0.8+heart+crossGlow*0.3+spokes)*saturate(i.color.a*_Tint.a);
    return half4(color*i.color.rgb*_Tint.rgb,alpha);
   }
   ENDHLSL
  }
 }
}
