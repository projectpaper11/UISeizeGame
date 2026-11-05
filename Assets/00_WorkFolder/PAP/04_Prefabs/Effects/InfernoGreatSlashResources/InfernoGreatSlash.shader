Shader "UISeize/InfernoGreatSlash"
{
 Properties
 {
  _Mode("0 Sword 1 Flame Trail 2 Glow 3 Flame 4 Crescent 5 Ash 6 Ember 7 Flash 8 Sword Flames",Float)=0
  _Intensity("Intensity",Float)=1
  _Opacity("Opacity",Range(0,1))=1
  [Enum(UnityEngine.Rendering.BlendMode)] _DstBlend("Destination Blend",Float)=1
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
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
   CBUFFER_START(UnityPerMaterial)
   float _Mode;
   float _Intensity;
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
   float AshHash(float2 p)
   {
    return frac(sin(dot(p,float2(127.1,311.7)))*43758.5453);
   }
   float AshNoise(float2 p)
   {
    float2 cell=floor(p);
    float2 f=frac(p);
    f=f*f*(3-2*f);
    return lerp(lerp(AshHash(cell),AshHash(cell+float2(1,0)),f.x),
                lerp(AshHash(cell+float2(0,1)),AshHash(cell+1),f.x),f.y);
   }
   half4 frag(Varyings i):SV_Target
   {
    float2 uv=i.uv;
    float2 p=uv*2-1;
    float t=_Time.y;
    float grain=AshNoise(uv*float2(27,39));
    float density=0;
    half3 rgb=0;
    if(_Mode<0.5)
    {
     // Wide physical blade, dark ink rim, asymmetric bevel, crossguard and wrapped grip.
     float bladeY=saturate((uv.y-0.24)/0.74);
     float bladeWidth=lerp(0.42,0.11,pow(bladeY,1.7));
     bladeWidth*=1-smoothstep(0.86,1,bladeY);
     float endMask=smoothstep(0.235,0.25,uv.y)*(1-smoothstep(0.985,1,uv.y));
     float body=(1-smoothstep(bladeWidth-0.012,bladeWidth+0.012,abs(p.x)))*endMask;
     float rim=(1-smoothstep(bladeWidth+0.045,bladeWidth+0.067,abs(p.x)))*endMask;
     float hilt=(1-smoothstep(0.10,0.12,abs(p.x)))*smoothstep(0.015,0.03,uv.y)*(1-smoothstep(0.24,0.25,uv.y));
     float guard=(1-smoothstep(0.74,0.86,abs(p.x)))*smoothstep(0.21,0.226,uv.y)*(1-smoothstep(0.265,0.28,uv.y));
     float guardRim=(1-smoothstep(0.86,0.91,abs(p.x)))*smoothstep(0.2,0.214,uv.y)*(1-smoothstep(0.278,0.289,uv.y));
     float gripBand=smoothstep(0.6,0.85,frac(uv.y*36))*hilt;
     float pommel=(1-smoothstep(0.11,0.16,abs(p.x)+abs(uv.y-0.035)*2.2))*smoothstep(0,0.012,uv.y);
     float bevel=saturate((p.x/max(0.012,bladeWidth)+1)*0.5);
     float brightEdge=exp2(-pow((p.x+bladeWidth*0.37)/max(0.012,bladeWidth*0.12),2)*2)*body;
     float innerEdge=exp2(-pow((abs(p.x)-bladeWidth*0.84)/0.028,2)*2)*body;
     half3 steel=lerp(half3(0.48,0.12,0.035),half3(1.05,0.54,0.18),bevel);
     steel+=half3(1.6,1.25,0.55)*brightEdge+half3(0.7,0.2,0.025)*innerEdge;
     rgb=half3(0.055,0.018,0.009)*saturate(rim-body)+steel*body;
     rgb+=half3(0.07,0.025,0.015)*guardRim+half3(0.82,0.36,0.065)*guard;
     rgb+=half3(0.16,0.065,0.03)*hilt+half3(0.3,0.13,0.035)*gripBand;
     rgb+=half3(0.86,0.35,0.07)*pommel;
     density=saturate(max(max(rim,hilt),max(guardRim,pommel)));
    }
    else if(_Mode<1.5)
    {
     // UV.x runs along the actual TrailRenderer path; UV.y runs across its width.
     float flow=AshNoise(float2(uv.x*31-t*4.5,uv.y*8));
     float tongues=AshNoise(float2(uv.x*57-t*3,uv.y*14));
     float jaggedWidth=0.63+(flow-0.5)*0.44;
     float edgeFall=1-smoothstep(jaggedWidth-0.13,jaggedWidth+0.06,abs(p.y));
     float filament=exp2(-pow((p.y-0.36)/0.12,2)*2);
     float carved=lerp(0.5,1,smoothstep(0.12,0.7,tongues));
     float tail=smoothstep(0,0.035,uv.x)*(1-smoothstep(0.94,1,uv.x));
     density=edgeFall*tail*carved;
     rgb=lerp(half3(0.7,0.065,0.008),half3(2.0,0.52,0.045),flow);
     rgb+=half3(3.0,1.7,0.45)*filament;
     rgb*=density;
    }
    else if(_Mode<2.5)
    {
     density=exp2(-p.y*p.y*5)*0.18;
     density*=smoothstep(0,0.04,uv.x)*(1-smoothstep(0.94,1,uv.x));
     rgb=half3(1.8,0.24,0.025)*density;
    }
    else if(_Mode<3.5)
    {
     float n=AshNoise(float2(uv.x*6,uv.y*7-t*4.5));
     float bend=0.17*sin(uv.y*5.3+t*3)+(n-0.5)*0.20;
     float taper=pow(saturate(1-uv.y),0.7);
     float d=abs(p.x-bend);
     float flameShape=(1-smoothstep(taper*0.52-0.12,taper*0.52+0.10,d));
     flameShape*=smoothstep(0,0.16,uv.y)*(1-smoothstep(0.87,1,uv.y));
     float coreBand=exp2(-pow(d/max(0.02,taper*0.16),2)*2)*taper;
     density=flameShape*lerp(0.55,1,n);
     rgb=(half3(1.4,0.19,0.015)+half3(2.4,1.0,0.14)*coreBand)*density;
    }
    else if(_Mode<4.5)
    {
     float radius=length(p);
     float theta=atan2(p.y,p.x);
     float arcMask=smoothstep(-0.14,0.05,p.y);
     float n=AshNoise(float2(theta*13,radius*40-t*2));
     float ringRadius=0.84+(n-0.5)*0.014;
     float sharpRidge=exp2(-pow((radius-ringRadius)/0.009,2)*2);
     float wake=exp2(-pow((radius-ringRadius+0.04)/0.055,2)*2);
     density=(sharpRidge+wake*0.38)*arcMask;
     rgb=(half3(3.4,1.65,0.36)*sharpRidge+half3(1.4,0.15,0.012)*wake*0.45)*arcMask;
    }
    else if(_Mode<5.5)
    {
     float n=AshNoise(float2(uv.x*5,uv.y*6-t*0.9));
     float cloud=exp2(-dot(p,p)*3.8)*smoothstep(0.10,0.7,n);
     density=cloud*0.22;
     rgb=lerp(half3(0.10,0.07,0.055),half3(0.23,0.13,0.07),n)*density;
    }
    else if(_Mode<6.5)
    {
     float diamond=abs(p.x)+abs(p.y)*0.88;
     density=1-smoothstep(0.3,0.98,diamond);
     float coreBand=exp2(-p.x*p.x*22-p.y*p.y*4);
     rgb=(half3(1.9,0.42,0.035)+half3(3.3,1.8,0.42)*coreBand)*density;
    }
    else if(_Mode<7.5)
    {
     float glare=exp2(-p.x*p.x*3-p.y*p.y*7);
     float rays=exp2(-pow(p.y/0.08,2)*2)*pow(saturate(1-abs(p.x)),0.6);
     density=saturate(glare*0.28+rays);
     rgb=(half3(2.2,0.55,0.06)*glare+half3(4.4,2.5,0.9)*rays)*density;
    }
    else
    {
     // A separate, locally attached flame sheath moves with the solid sword.
     float y=saturate((uv.y-0.18)/0.82);
     float n=AshNoise(float2(uv.x*11,uv.y*18-t*7));
     float tongues=AshNoise(float2(uv.x*23,uv.y*29-t*4));
     float halfWidth=lerp(0.38,0.07,pow(y,1.5))*(1-smoothstep(0.88,1,y));
     float d=abs(p.x)+(n-0.5)*0.13;
     float outerFlame=1-smoothstep(halfWidth+0.02,halfWidth+0.24,d);
     float hollow=1-smoothstep(max(0.005,halfWidth-0.09),halfWidth,d);
     float ends=smoothstep(0.16,0.25,uv.y)*(1-smoothstep(0.98,1,uv.y));
     density=outerFlame*(1-hollow*0.55)*ends*lerp(0.5,1,tongues);
     rgb=lerp(half3(0.95,0.085,0.008),half3(2.5,0.65,0.055),n)*density;
    }
    half fade=saturate(i.color.a)*_Opacity;
    return half4(rgb*i.color.rgb*_Intensity*fade,saturate(density)*fade);
   }
   ENDHLSL
  }
 }
}
