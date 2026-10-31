Shader "UISeize/PointingHand"
{
 Properties
 {
  _MainTex("Texture",2D)="white"{}
  [HDR] _Tint("Tint",Color)=(1,1,1,1)
  [HDR] _EmissionColor("Emission Color",Color)=(1,0.7,0.2,1)
  _EmissionStrength("Emission Strength",Float)=0
  _Monochrome("Use Texture As White Mask",Float)=0
  _BrushGrain("Dry Brush Grain",Range(0,1))=0
  _Saturation("Color Saturation",Range(0,1))=1
  _Brightness("Color Brightness",Range(0,2))=1
  _Blur("Glow Blur",Range(0,0.02))=0
  _UseSpriteColor("SpriteRenderer Color",Float)=1
  [Enum(UnityEngine.Rendering.BlendMode)] _DstBlend("Destination Blend",Float)=10
 }
 SubShader
 {
  Tags {"RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent"}
  Blend SrcAlpha [_DstBlend]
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
   half4 _Tint;
   half4 _EmissionColor;
   float _EmissionStrength;
   float _Monochrome;
   float _BrushGrain;
   float _Saturation;
   float _Brightness;
   float _UseSpriteColor;
   float _Blur;
   CBUFFER_END
   struct Attributes {COMMON_2D_INPUTS half4 color:COLOR;};
   struct Varyings {COMMON_2D_OUTPUTS half4 color:COLOR;};
   Varyings vert(Attributes v)
   {
    UNITY_SETUP_INSTANCE_ID(v);
    SetUpSpriteInstanceProperties();
    Varyings o=(Varyings)0;UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
    if(_UseSpriteColor>0.5){v.positionOS=UnityFlipSprite(v.positionOS,unity_SpriteProps.xy);v.color*=unity_SpriteColor;}
    o.positionCS=TransformObjectToHClip(v.positionOS);o.uv=v.uv;o.color=v.color;return o;
   }
   half4 frag(Varyings i):SV_Target
   {
    half4 texel=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,i.uv);
    if(_Blur>0.00001)
    {
     float2 b=float2(_Blur,0);
     texel*=0.3h;
     texel+=(SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,i.uv+b)+SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,i.uv-b)+SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,i.uv+b.yx)+SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,i.uv-b.yx))*0.175h;
    }
    half hot=saturate((max(texel.r,max(texel.g,texel.b))-0.25h)*1.6h);
    half3 color=lerp(texel.rgb,texel.rrr,_Monochrome)*_Tint.rgb*i.color.rgb;
    color+=_EmissionColor.rgb*_EmissionStrength*hot*i.color.rgb;
    half luminance=dot(color,half3(0.2126h,0.7152h,0.0722h));
    color=lerp(luminance.xxx,color,_Saturation)*_Brightness;
    half alpha=texel.a*_Tint.a*i.color.a;
    if(_BrushGrain>0.001)
    {
     float2 cell=floor(i.uv*float2(220,110));
     half grain=frac(sin(dot(cell,float2(12.9898,78.233)))*43758.5453);
     half dry=smoothstep(0.1h,0.28h,grain);
     alpha*=lerp(1.0h,dry,_BrushGrain);
    }
    return half4(color,alpha);
   }
   ENDHLSL
  }
 }
}
