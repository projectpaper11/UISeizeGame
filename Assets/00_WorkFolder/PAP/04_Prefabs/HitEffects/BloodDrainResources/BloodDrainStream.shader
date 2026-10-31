Shader "UISeize/BloodDrainStream"
{
 Properties
 {
  [PerRendererData] _MainTex("Sprite Geometry Source",2D)="white"{}
  [HDR] _Tint("Blood Tint",Color)=(1,1,1,1)
  [HDR] _EmissionColor("Blood Beam Emission",Color)=(3.2,0.09,0.3,1)
  _EmissionStrength("Emission Strength",Float)=0.9
  _HalfWidth("Main Stream Half Width",Range(0.005,0.1))=0.013
  _VeinWidth("Fine Vein Width",Float)=0.0055
  _VeinSpread("Vein Fan Width",Float)=0.2
  _FlowSpeed("Blood Flow Speed",Float)=1.4
  _Brightness("Brightness",Range(0,2))=1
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
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
   CBUFFER_START(UnityPerMaterial)
    half4 _Tint;
    half4 _EmissionColor;
    float _EmissionStrength, _HalfWidth, _VeinWidth, _VeinSpread, _FlowSpeed, _Brightness;
   CBUFFER_END
   struct Attributes {float3 positionOS:POSITION; float2 uv:TEXCOORD0; half4 color:COLOR; UNITY_VERTEX_INPUT_INSTANCE_ID};
   struct Varyings {float4 positionCS:SV_POSITION; float2 uv:TEXCOORD0; half4 color:COLOR; UNITY_VERTEX_OUTPUT_STEREO};
   Varyings vert(Attributes v)
   {
    UNITY_SETUP_INSTANCE_ID(v);
    Varyings o=(Varyings)0;
    UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
    o.positionCS=TransformObjectToHClip(v.positionOS);
    o.uv=float2(v.uv.y,1.0-v.uv.x);
    o.color=v.color;
    return o;
   }
   float2 Vein(float2 uv,float direction,float reach,float join,float seed,float phase)
   {
    float t=saturate((uv.y-join)/(1.0-join));
    // Six unequal, gently angular paths merge into the main blood beam.
    float bend=sin(t*11.0+seed)*sin(t*3.14159265);
    float center=0.5+direction*_VeinSpread*reach*pow(t,1.18)+0.012*bend;
    float width=_VeinWidth*(0.72+0.20*sin(uv.y*29.0+seed)) * lerp(0.6,1.0,t);
    float distanceToVein=abs(uv.x-center);
    float aa=max(fwidth(distanceToVein),0.0004);
    float gate=smoothstep(join,join+0.035,uv.y);
    float solid=(1-smoothstep(width,width+aa,distanceToVein))*gate;
    float halo=exp2(-distanceToVein*distanceToVein/max(width*width*7.0,0.00001))*gate;
    return float2(solid,halo);
   }
   half4 frag(Varyings i):SV_Target
   {
    float2 uv=i.uv;
    float y=saturate(uv.y);
    float phase=y*25.0+_Time.y*_FlowSpeed*6.2831853;
    float center=0.5+0.0025*sin(y*18.0+0.8)*sin(y*3.14159265);
    float width=_HalfWidth*(0.86+0.14*sin(phase));
    width*=lerp(0.55,1.0,smoothstep(0.0,0.4,y));
    float d=abs(uv.x-center);
    float aa=max(fwidth(d),0.0004);
    float mainBody=1-smoothstep(width,width+aa,d);
    float core=1-smoothstep(width*0.20,width*0.44+aa,d);
    float halo=exp2(-d*d/max(width*width*8.0,0.00001));
    float2 veins=0;
    veins=max(veins,Vein(uv,-1,1.00,0.30,0.2,phase));
    veins=max(veins,Vein(uv, 1,0.91,0.37,1.7,phase));
    veins=max(veins,Vein(uv,-1,0.60,0.53,2.9,phase));
    veins=max(veins,Vein(uv, 1,0.58,0.60,4.1,phase));
    veins=max(veins,Vein(uv,-1,0.30,0.72,5.4,phase));
    veins=max(veins,Vein(uv, 1,0.25,0.77,6.6,phase));
    float body=max(mainBody,veins.x);
    float glow=max(halo,veins.y);
    float flow=0.65+0.35*smoothstep(-0.4,0.65,sin(phase));
    half3 red=lerp(half3(0.22,0.002,0.025),half3(0.72,0.015,0.07),body);
    red+=_EmissionColor.rgb*_EmissionStrength*(core*0.95+veins.x*0.62*flow);
    red=lerp(_EmissionColor.rgb*0.3,red,saturate(body));
    float ends=smoothstep(0,0.012,y)*(1-smoothstep(0.985,1,y));
    half alpha=max(body,glow*0.22)*ends*saturate(i.color.a*_Tint.a);
    return half4(red*i.color.rgb*_Tint.rgb*_Brightness,alpha);
   }
   ENDHLSL
  }
 }
}
