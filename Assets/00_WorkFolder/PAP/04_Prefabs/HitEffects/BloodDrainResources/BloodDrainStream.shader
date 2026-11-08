Shader "UISeize/BloodDrainStream"
{
 Properties
 {
  [PerRendererData] _MainTex("Sprite Geometry Source",2D)="white"{}
  [HDR] _Tint("Blood Tint",Color)=(1,1,1,1)
  [HDR] _EmissionColor("Blood Beam Emission",Color)=(3.2,0.09,0.3,1)
  _EmissionStrength("Emission Strength",Float)=0.9
  _HalfWidth("Main Stream Half Width",Range(0.005,0.1))=0.013
  _VeinWidth("Fine Vein Width",Float)=0.0028
  _VeinSpread("Vein Fan Width",Float)=0.03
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
   struct Varyings {float4 positionCS:SV_POSITION; float2 uv:TEXCOORD0; float3 positionWS:TEXCOORD1; float3 originWS:TEXCOORD2; half4 color:COLOR; UNITY_VERTEX_OUTPUT_STEREO};
   Varyings vert(Attributes v)
   {
    UNITY_SETUP_INSTANCE_ID(v);
    Varyings o=(Varyings)0;
    UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
    o.positionCS=TransformObjectToHClip(v.positionOS);
    o.positionWS=TransformObjectToWorld(v.positionOS);
    o.originWS=TransformObjectToWorld(float3(0,0,0));
    o.uv=float2(v.uv.y,1.0-v.uv.x);
    o.color=v.color;
    return o;
   }
   float2 Vein(float2 uv,float direction,float reach,float join,float seed,float phase,float spread)
   {
    float t=saturate((uv.y-join)/(1.0-join));
    // Short straight vein roots stay inside the wound orb.
    float visibility=saturate(spread/max(_VeinSpread,0.0001));
    float center=0.5+direction*spread*reach*t;
    float width=_VeinWidth*(0.72+0.20*sin(uv.y*29.0+seed))*lerp(0.6,1.0,t)*visibility;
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
    float center=0.5;
    float width=_HalfWidth;
    width*=lerp(0.55,1.0,smoothstep(0.0,0.4,y));
    float d=abs(uv.x-center);
    float aa=max(fwidth(d),0.0004);
    float mainBody=1-smoothstep(width,width+aa,d);
    float core=1-smoothstep(width*0.20,width*0.44+aa,d);
    float halo=exp2(-d*d/max(width*width*8.0,0.00001));
    // Recover physical line dimensions from the UV/world-position Jacobian.
    // This keeps the fan at the orb even for a very long runtime Destination.
    float2 dxUV=ddx(uv),dyUV=ddy(uv);
    float3 dxWS=ddx(i.positionWS),dyWS=ddy(i.positionWS);
    float determinant=dxUV.x*dyUV.y-dxUV.y*dyUV.x;
    float inverseDet=rcp(abs(determinant)>1e-8?determinant:(determinant<0?-1e-8:1e-8));
    float lineWidthWS=max(length((dxWS*dyUV.y-dyWS*dxUV.y)*inverseDet),0.0001);
    float lineLengthWS=max(length((dyWS*dxUV.x-dxWS*dyUV.x)*inverseDet),0.0001);
    float fanVisibility=smoothstep(2.5,4.8,lineWidthWS);
    float fanSpread=_VeinSpread*fanVisibility;
    float fanReachUV=clamp(fanSpread*lineWidthWS/lineLengthWS,0.0001,0.5);
    float2 fanUV=float2(uv.x,(uv.y-(1.0-fanReachUV))/fanReachUV);
    float2 veins=0;
    veins=max(veins,Vein(fanUV,-1,1.00,0.30,0.2,phase,fanSpread));
    veins=max(veins,Vein(fanUV, 1,0.91,0.37,1.7,phase,fanSpread));
    veins=max(veins,Vein(fanUV,-1,0.60,0.53,2.9,phase,fanSpread));
    veins=max(veins,Vein(fanUV, 1,0.58,0.60,4.1,phase,fanSpread));
    veins=max(veins,Vein(fanUV,-1,0.30,0.72,5.4,phase,fanSpread));
    veins=max(veins,Vein(fanUV, 1,0.25,0.77,6.6,phase,fanSpread));
    float3 crossVector=(dxWS*dyUV.y-dyWS*dxUV.y)*inverseDet;
    float3 alongVector=(dyWS*dxUV.x-dxWS*dyUV.x)*inverseDet;
    float3 tailCenterWS=i.positionWS+crossVector*(0.5-uv.x)+alongVector*(1.0-uv.y);
    float fanRadiusWS=fanSpread*lineWidthWS;
    float contactMask=1.0-smoothstep(max(fanRadiusWS*0.2,0.0001),max(fanRadiusWS*0.8,0.0002),length(tailCenterWS-i.originWS));
    veins*=fanVisibility*contactMask;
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
