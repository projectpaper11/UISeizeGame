// ShockwaveRingGraph.shadergraph 의 Custom Function 노드에서 쓰는 함수들.
// 파동 데이터는 ShockwaveRing.cs 가 전역 변수로 매 프레임 넘겨준다.
//   _ShockwaveA[i] = (중심 UV x, 중심 UV y, 반지름, 굴절 세기)   반지름/두께 단위: 화면 높이 = 1
//   _ShockwaveB[i] = (링 두께, RGB 분리, 테두리 밝기, 0)
#ifndef SHOCKWAVE_RING_INCLUDED
#define SHOCKWAVE_RING_INCLUDED

#define MAX_SHOCKWAVES 8

int    _ShockwaveCount;
float4 _ShockwaveA[MAX_SHOCKWAVES];
float4 _ShockwaveB[MAX_SHOCKWAVES];

// 화면 UV 를 받아 R/G/B 채널별로 샘플링할 굴절된 UV 와 테두리 밝기를 돌려준다.
void ShockwaveRingUV_float(float4 ScreenPos, float Intensity,
                           out float2 UVR, out float2 UVG, out float2 UVB, out float Rim)
{
    float2 uv = ScreenPos.xy;
    UVR = uv; UVG = uv; UVB = uv; Rim = 0;
    if (_ShockwaveCount <= 0)
        return;

    float aspect = _ScreenParams.x / _ScreenParams.y;
    float2 offset = 0;
    float  chroma = 0;

    [loop]
    for (int i = 0; i < MAX_SHOCKWAVES; i++)
    {
        if (i >= _ShockwaveCount) break;

        float4 a = _ShockwaveA[i];
        float4 b = _ShockwaveB[i];
        float thickness = max(b.x, 1e-4);

        // 화면 비율 보정해서 원형으로
        float2 d = uv - a.xy;
        d.x *= aspect;
        float dist = length(d);

        // 링 안에서 -1(안쪽 끝) ~ 0(링 중앙) ~ 1(바깥 끝)
        float t = (dist - a.z) / thickness;
        if (abs(t) >= 1) continue;

        // 도넛 단면: 가운데 두껍고 양 끝이 0으로 부드럽게
        float ring = 1 - t * t;
        ring *= ring;

        // 안쪽은 바깥으로, 바깥쪽은 안쪽으로 당겨 렌즈처럼 휘게 (t * ring 최대값 약 0.286 -> 1로 정규화)
        float bend = t * ring * 3.5;
        float2 dir = d / max(dist, 1e-5);
        float2 o = dir * (bend * a.w);
        o.x /= aspect;

        offset += o;
        chroma += ring * b.y;
        Rim    += ring * b.z * saturate(a.w * 25);
    }

    offset *= Intensity;
    chroma = saturate(chroma);

    // 굴절 방향으로 RGB 를 살짝 다르게 밀어 색수차
    UVR = uv - offset * (1 + chroma);
    UVG = uv - offset;
    UVB = uv - offset * (1 - chroma);
}

// 채널별 샘플을 합치고 테두리 빛을 더한다.
void ShockwaveRingComposite_float(float4 R, float4 G, float4 B, float Rim, float4 RimColor, float Intensity,
                                  out float3 Color)
{
    Color = float3(R.r, G.g, B.b) + RimColor.rgb * (Rim * Intensity);
}

// Half 정밀도 그래프용
void ShockwaveRingUV_half(half4 ScreenPos, half Intensity,
                          out half2 UVR, out half2 UVG, out half2 UVB, out half Rim)
{
    float2 r, g, b; float rim;
    ShockwaveRingUV_float(ScreenPos, Intensity, r, g, b, rim);
    UVR = r; UVG = g; UVB = b; Rim = rim;
}

void ShockwaveRingComposite_half(half4 R, half4 G, half4 B, half Rim, half4 RimColor, half Intensity,
                                 out half3 Color)
{
    float3 c;
    ShockwaveRingComposite_float(R, G, B, Rim, RimColor, Intensity, c);
    Color = c;
}

#endif
