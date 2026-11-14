Shader "UISeize/ShortBurn"
{
 Properties
 {
  _MainTex("Unused Particle Texture",2D)="white"{}
  [HDR] _Tint("Tint",Color)=(1,1,1,1)
  _Mode("1 Heat Glow 2 Soft Motes 3 Ash 4 Warm Haze 5 Heat Curls",Float)=4
  _EmissionStrength("Heat Intensity",Float)=0.75
 }
 SubShader
 {
  Tags {"RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent"}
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
    float _Mode, _EmissionStrength;
   CBUFFER_END
   struct Attributes {float3 positionOS:POSITION;float2 uv:TEXCOORD0;half4 color:COLOR;UNITY_VERTEX_INPUT_INSTANCE_ID};
   struct Varyings {float4 positionCS:SV_POSITION;float2 uv:TEXCOORD0;half4 color:COLOR;UNITY_VERTEX_OUTPUT_STEREO};
   Varyings vert(Attributes v)
   {
    UNITY_SETUP_INSTANCE_ID(v);
    Varyings o=(Varyings)0;
    UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
    o.positionCS=TransformObjectToHClip(v.positionOS);
    o.uv=v.uv;
    o.color=v.color;
    return o;
   }
   float BurnHash21(float2 p){return frac(sin(dot(p,float2(127.1,311.7)))*43758.5453);}
   float BurnNoise(float2 p)
   {
    float2 k=floor(p),f=frac(p);
    f=f*f*(3-2*f);
    return lerp(lerp(BurnHash21(k),BurnHash21(k+float2(1,0)),f.x),lerp(BurnHash21(k+float2(0,1)),BurnHash21(k+1),f.x),f.y);
   }
   float BurnFlowNoise(float2 p){return BurnNoise(p)*0.67+BurnNoise(p*2.1+13.4)*0.33;}
   half4 frag(Varyings i):SV_Target
   {
    float2 uv=i.uv;
    float2 p=(uv-0.5)*2;
    half3 color=0;
    float alpha=0;
    float burnTime=_Time.y;
    if(_Mode>4.5)
    {
     // Feathered incandescent heat curls, carried by a low-opacity wisp.
     float y=saturate(uv.y);
     float n=BurnFlowNoise(float2(uv.x*4,y*6-burnTime*4.0));
     float center=0.5+0.16*sin(y*4.8+0.8+burnTime*2.1)+(n-0.5)*0.04;
     float d=abs(uv.x-center);
     float veil=exp2(-pow(d/0.18,2)*2);
     float hot=exp2(-pow(d/0.055,2)*2);
     float ends=pow(saturate(sin(y*3.14159265)),0.7);
     alpha=(veil*0.32+hot*0.32)*ends*lerp(0.6,1,n);
     color=lerp(half3(1.5,0.35,0.06),half3(2.4,1.1,0.25),hot)*_EmissionStrength;
    }
    else if(_Mode<1.5)
    {
     // A faint heat wash; no bright solid center.
     alpha=exp2(-dot(p,p*float2(1,1.25))*4)*0.20;
     color=half3(1.4,0.38,0.07)*_EmissionStrength;
    }
    else if(_Mode<2.5)
    {
     float2 stretched=p*float2(1.8,1.1);
     alpha=exp2(-dot(stretched,stretched)*3.5)*0.42;
     color=half3(1.1,0.35,0.06)*_EmissionStrength;
    }
    else
    {
     float n=BurnFlowNoise(uv*3.8-float2(burnTime*0.35,burnTime*0.8));
     float n2=BurnFlowNoise(uv*5.1+float2(7.3,-burnTime*0.6));
     float2 q=p+float2((n-0.5)*0.24,(n2-0.5)*0.18);
     float r2=dot(q,q);
     float feather=exp2(-r2*3.1)*(1-smoothstep(0.55,1.08,sqrt(r2)));
     float density=lerp(0.5,1,smoothstep(0.18,0.82,n))*lerp(0.78,1,n2);
     if(_Mode<3.5)
     {
      color=half3(0.25,0.22,0.20);
      alpha=feather*density*0.15;
     }
     else
     {
      // Translucent orange-gray smoke expanding through soft, broken density.
      color=lerp(half3(0.48,0.20,0.10),half3(1.05,0.43,0.13),n)*_EmissionStrength;
      alpha=feather*density*0.30;
     }
    }
    return half4(color*_Tint.rgb*i.color.rgb,saturate(alpha*_Tint.a*i.color.a));
   }
   ENDHLSL
  }
 }
}
