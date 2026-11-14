Shader "UISeize/MeteorShower"
{
 Properties
 {
  [PerRendererData] _MainTex("Sprite Canvas",2D)="white"{}
  [HDR] _Tint("Star Face",Color)=(0.98,0.98,1,1)
  _ShadowColor("Star Facet",Color)=(0.68,0.66,0.90,1)
  _OutlineColor("Ink Edge",Color)=(0.18,0.25,0.64,1)
  [HDR] _EmissionColor("Magic Light",Color)=(0.65,0.78,1.6,1)
  _EmissionStrength("Emission Strength",Float)=0.8
  _Radius("Star Radius",Float)=0.72
  [HideInInspector] _InnerRatio("Legacy Inner Radius",Float)=0.46
  _StarAspect("Horizontal Tip Ratio",Float)=0.78
  _Concavity("Concave Tip Shape",Float)=0.58
  _OutlineWidth("Ink Width",Float)=0.045
  _SpinSpeed("Spin Radians Per Second",Float)=0
  _ShapeMode("0 Spell Star, 1 Halo, 2 Spark, 3 Ribbon, 4 Streak, 5 Wave, 6 Orbit",Float)=0
  _UseSpriteColor("SpriteRenderer Color",Float)=0
  [Enum(UnityEngine.Rendering.BlendMode)] _DstBlend("Destination Blend",Float)=10
 }
 SubShader
 {
  Tags {"RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" "CanUseSpriteAtlas"="False"}
  Blend SrcAlpha [_DstBlend]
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
   half4 _Tint,_ShadowColor,_OutlineColor,_EmissionColor;
   float _EmissionStrength,_Radius,_StarAspect,_Concavity,_InnerRatio,_OutlineWidth,_SpinSpeed,_ShapeMode,_UseSpriteColor;
   CBUFFER_END
   struct Attributes {COMMON_2D_INPUTS half4 color:COLOR;};
   struct Varyings {COMMON_2D_OUTPUTS half4 color:COLOR;};
   Varyings vert(Attributes v)
   {
    UNITY_SETUP_INSTANCE_ID(v);
    SetUpSpriteInstanceProperties();
    Varyings o=(Varyings)0;
    UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
    if(_UseSpriteColor>0.5){v.positionOS=UnityFlipSprite(v.positionOS,unity_SpriteProps.xy);v.color*=unity_SpriteColor;}
    o.positionCS=TransformObjectToHClip(v.positionOS);o.uv=v.uv;o.color=v.color;return o;
   }
   float StarDistance(float2 p)
   {
    // Four long cardinal tips with concave sides: the reference's spell star.
    float radius=max(length(p),0.000001);
    float2 direction=abs(p)/radius;
    float sum=pow(direction.x/max(_Radius*_StarAspect,0.0001),_Concavity)
             +pow(direction.y/max(_Radius,0.0001),_Concavity);
    float boundary=min(pow(rcp(max(sum,0.0001)),rcp(_Concavity)),_Radius);
    // Regularize the center so derivatives cannot create a translucent pixel.
    boundary=lerp(_Radius*0.31,boundary,smoothstep(0.0,_Radius*0.27,radius));
    return radius-boundary;
   }
   half4 frag(Varyings i):SV_Target
   {
    float2 p=(i.uv-0.5)*2.0;
    half4 tint=_Tint*i.color;
    if(_ShapeMode>5.5)
    {
     float sn=sin(-0.20),cs=cos(-0.20);
     float2 q=float2(cs*p.x-sn*p.y,sn*p.x+cs*p.y)/float2(0.94,0.50);
     float r=length(q),angle=atan2(q.y,q.x)+_Time.y*0.35;
     float aa=max(fwidth(r),0.002);
     float band=1.0-smoothstep(0.065-aa,0.065+aa,abs(r-0.84));
     float highlight=1.0-smoothstep(0.017-aa,0.017+aa,abs(r-0.82));
     float ends=smoothstep(0.15,0.43,abs(cos(angle)));
     half3 ribbon=lerp(_OutlineColor.rgb,_Tint.rgb,0.78);
     ribbon=lerp(ribbon,_ShadowColor.rgb,highlight*0.85);
     ribbon+=_EmissionColor.rgb*_EmissionStrength;
     return half4(ribbon*i.color.rgb,band*ends*tint.a);
    }

    if(_ShapeMode>4.5)
    {
     float r=length(p);
     float band=exp2(-pow((r-0.64)/0.065,2.0));
     float halo=exp2(-pow((r-0.64)/0.18,2.0))*0.22;
     float notches=0.82+0.18*cos(atan2(p.y,p.x)*12.0);
     return half4((_Tint.rgb*0.15+_EmissionColor.rgb*_EmissionStrength)*i.color.rgb,(band*notches+halo)*tint.a);
    }
    if(_ShapeMode>2.5)
    {
     float stripe;
     if(_ShapeMode>3.5){stripe=exp2(-p.x*p.x*55.0)*(1.0-smoothstep(0.3,1.0,abs(p.y)));}
     else{stripe=exp2(-p.y*p.y*9.0);}
     return half4((tint.rgb*0.2+_EmissionColor.rgb*_EmissionStrength)*i.color.rgb,stripe*tint.a);
    }
    float angle=_Time.y*_SpinSpeed;
    float sn=sin(angle),cs=cos(angle);
    p=float2(cs*p.x-sn*p.y,sn*p.x+cs*p.y);
    float d=StarDistance(p);
    float aa=max(fwidth(d),0.001);
    float silhouette=1.0-smoothstep(-aa,aa,d);
    if(_ShapeMode>0.5&&_ShapeMode<1.5)
    {
     float halo=exp2(-max(d,0.0)*max(d,0.0)*45.0);
     float aura=exp2(-dot(p,p)*5.5);
     float alpha=(halo*0.28+aura*0.12)*tint.a;
     return half4(_EmissionColor.rgb*_EmissionStrength*i.color.rgb,alpha);
    }
    // Three crisp layers preserve the white center and cobalt contour.
    float inkWidth=_OutlineWidth*(_ShapeMode>1.5?0.8:1.0);
    float interior=1.0-smoothstep(-inkWidth-aa,-inkWidth+aa,d);
    float whiteCore=1.0-smoothstep(-inkWidth*2.1-aa,-inkWidth*2.1+aa,d);
    float facet=step(0.0,p.x+0.34*p.y);
    half3 lavender=_ShadowColor.rgb*lerp(0.94,1.0,facet);
    half3 face=lerp(lavender,_Tint.rgb,whiteCore);
    float heart=exp2(-dot(p,p)*26.0);
    face+=_EmissionColor.rgb*_EmissionStrength*(0.07+heart*0.22)*whiteCore;
    half3 color=lerp(_OutlineColor.rgb,face,interior);
    return half4(color*i.color.rgb,silhouette*tint.a);
   }
   ENDHLSL
  }
 }
}
