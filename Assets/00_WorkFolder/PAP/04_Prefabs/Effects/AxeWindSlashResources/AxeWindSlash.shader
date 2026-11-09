Shader "UISeize/AxeWindSlash"
{
 Properties
 {
  [PerRendererData] _MainTex("Pierce Wind Texture",2D)="white"{}
  [HDR] _Tint("Wind Face",Color)=(0.94,0.96,0.94,1)
  [HDR] _FinishTint("Slash Finish Tint",Color)=(1.25,0.035,0.045,1)
  _ShadowColor("Wind Shadow",Color)=(0.42,0.49,0.52,1)
  [HDR] _EmissionColor("Edge Light",Color)=(1.0,1.08,1.10,1)
  _EmissionStrength("Emission Strength",Float)=0.2
  _Mode("0 Sweeping Arc, 1 Wind Tuft, 2 Speed Thread, 3 Soft Air",Float)=0
  [Toggle] _UseArcArtwork("Crescent Artwork",Float)=0
  _Radius("Arc Radius",Float)=0.70
  _BandWidth("Wind Width",Float)=0.30
  _StartAngle("Swing Start Degrees",Float)=-105
  _EndAngle("Swing End Degrees",Float)=65
  _TailAngle("Following Wind Degrees",Float)=110
  [Enum(UnityEngine.Rendering.BlendMode)] _DstBlend("Destination Blend",Float)=10
 }
 SubShader
 {
  Tags {"RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" "CanUseSpriteAtlas"="False"}
  Blend SrcAlpha [_DstBlend]
  ZWrite Off
  Cull Off
  Pass
  {
   Tags {"LightMode"="SRPDefaultUnlit"}
   HLSLPROGRAM
   #pragma target 3.0
   #pragma vertex vert
   #pragma fragment frag
   #pragma multi_compile_instancing
   #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/Core2D.hlsl"
   TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
   CBUFFER_START(UnityPerMaterial)
   half4 _Tint,_ShadowColor,_EmissionColor,_FinishTint;
   float _EmissionStrength,_Mode,_Radius,_BandWidth,_StartAngle,_EndAngle,_TailAngle,_UseArcArtwork;
   CBUFFER_END
   struct Attributes {COMMON_2D_INPUTS half4 color:COLOR;};
   struct Varyings {COMMON_2D_OUTPUTS half4 color:COLOR;};
   Varyings vert(Attributes v)
   {
    UNITY_SETUP_INSTANCE_ID(v);
    Varyings o=(Varyings)0;
    UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
    o.positionCS=TransformObjectToHClip(v.positionOS);
    o.uv=v.uv;o.color=v.color;
    return o;
   }
   half4 frag(Varyings i):SV_Target
   {
    float2 p=(i.uv-0.5)*2.0;
    if(_Mode>2.5)
    {
     float mask=exp2(-dot(p,p)*7.0);
     return half4(_Tint.rgb,mask*_Tint.a*i.color.a);
    }
    float2 sampleUV;
    float gate=1.0;
    float redMix=0.0;
    if(_Mode<0.5)
    {
     // Red carries normalized age. The arc renderers pass it through without color-space conversion.
     float age=saturate(i.color.r);
     const float writeEnd=0.44;
     float writeAge=min(age,writeEnd);
     float sweep=writeAge/writeEnd;
     redMix=smoothstep(0.18,0.70,sweep);
     float head=radians(lerp(_StartAngle,_EndAngle,sweep));
     float theta=atan2(p.x,p.y);
     float lag=atan2(sin(head-theta),cos(head-theta));
     float tail=radians(_TailAngle);
     float formed=max(head-radians(_StartAngle),0.0001);
     float available=min(tail,formed);
     if(lag<0.0||lag>available) return half4(0,0,0,0);
     float along=pow(saturate(1.0-lag/tail),1.35);
     // Open the arc outward from the emitter while retaining its swept edge.
     float expansion=smoothstep(0.0,0.24,sweep);
     float radius=_Radius*expansion;
     // Keep the end of the cut in place and dissolve the wind across its width.
     float release=saturate((age-writeEnd)/(1.0-writeEnd));
     float tailWeight=saturate(lag/available);
     float dissolve=smoothstep(0.0,1.0,release+0.38*tailWeight*release*(1.0-release));
     float widthScale=lerp(1.0,0.67,dissolve);
     gate=smoothstep(0.0,0.025,lag)*smoothstep(0.0,0.16,available-lag);
     if(_UseArcArtwork>0.5)
     {
      // Map the swept angle to the painted crescent, keeping its alpha silhouette.
      float angleFromStart=head-radians(_StartAngle)-lag;
      float swingAngle=max(radians(_EndAngle-_StartAngle),0.0001);
      float artworkAngle=radians(lerp(-96.0,96.0,saturate(angleFromStart/swingAngle)));
      float artworkRadius=max(0.0,radius+(length(p)-radius)/widthScale);
      artworkRadius*=0.5/max(expansion,0.12);
      sampleUV=float2(0.5,0.48)+float2(sin(artworkAngle),cos(artworkAngle))*artworkRadius;
      if(any(sampleUV<0.0)||any(sampleUV>1.0)) return half4(0,0,0,0);
     }
     else
     {
      float width=_BandWidth*max(expansion,0.12)*widthScale;
      float across=(length(p)-radius)/max(width,0.001)+0.5;
      if(across<0.0||across>1.0) return half4(0,0,0,0);
      sampleUV=float2(along,across);
      gate*=smoothstep(0.0,0.055,across)*(1.0-smoothstep(0.945,1.0,across));
     }
     gate*=1.0-dissolve;
    }
    else
    {
     // Pierce's point faces +X in the source; this maps it to local +Y.
     sampleUV=float2(i.uv.y,i.uv.x);
    }
    half4 tex=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,sampleUV);
    float light=dot(tex.rgb,float3(0.2126,0.7152,0.0722));
    float face=smoothstep(0.46,0.68,light);
    half3 rgb=lerp(_ShadowColor.rgb,_Tint.rgb,face);
    rgb+=_EmissionColor.rgb*_EmissionStrength*face;
    half luminance=dot(rgb,half3(0.2126,0.7152,0.0722));
    rgb=lerp(rgb,luminance*_FinishTint.rgb,redMix);
    float alpha=tex.a*smoothstep(0.035,0.32,tex.a)*gate*_Tint.a*i.color.a;
    return half4(rgb,alpha);
   }
   ENDHLSL
  }
 }
}
