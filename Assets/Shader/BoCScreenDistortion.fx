float uTime;
float uProgress;
float2 uScreenResolution;  // 屏幕分辨率
float4x4 uTransform;
float uOpacity;
float uIntensity;
sampler uImage0 : register(s0);
sampler uImage1 : register(s1);
sampler uImage2 : register(s2);
float2 uImageSize0;
float2 uImageSize1;
float3 uColor;
float2 uImageOffset;
// 扭曲参数
float g_Distort1Amount = 2.8;     // 扭曲强度
float g_ChromaSpreadAmount = 1.2; // 色差强度

struct VSInput
{
    float4 Position : POSITION0;
    float2 TexCoord : TEXCOORD0;
    float4 Color : COLOR0;
};

struct PSInput
{
    float4 Position : SV_POSITION;
    float2 TexCoord : TEXCOORD0;
    float4 Color : COLOR0;
};

// 从GLSL移植的映射函数
float2 mapp(float2 pos, float4 fromRect, float4 toRect)
{
    return (pos - fromRect.xy) / (fromRect.zw - fromRect.xy) * (toRect.zw - toRect.xy) + toRect.xy;
}


// 像素着色器
float4 DistortPS(PSInput input) : COLOR0
{
    float2 center = float2(0.5, 0.5);
    float2 uv = (input.TexCoord - center) * uColor.r;

    float angle = uColor.g;
    float s = sin(angle);
    float c = cos(angle);

    float2 rotatedCoords;
    rotatedCoords.x = uv.x * c - uv.y * s;
    rotatedCoords.y = uv.x * s + uv.y * c;

    uv = rotatedCoords + center;

    // 扭曲参数
    float2 g_Distort1Scale = float2(30.0, 15.0);
    float2 g_DistortTextureTexelSize = uImageSize1; // 使用纹理实际尺寸
    float g_Distort1Speed = 0.01;

    // 计算倒数
    float2 rcpDistort1Scale = float2(1.0 / g_Distort1Scale.x, 1.0 / g_Distort1Scale.y);

    // 计算噪声坐标
    float2 noise1coord = (mapp(uv + uImageOffset,
                              float4(0.0, 0.0, 1.0, 1.0),
                              float4(0.0, 0.0, uScreenResolution.x, uScreenResolution.y)) / g_DistortTextureTexelSize) * rcpDistort1Scale;

    // 添加时间偏移
    noise1coord.y += g_Distort1Speed * uTime;

    // 应用fract
    noise1coord.x = frac(noise1coord.x);
    noise1coord.y = frac(noise1coord.y);

    // 采样噪声纹理
    float4 noise1col = tex2D(uImage1, mapp(noise1coord,
                                                 float4(0.0, 0.0, 1.0, 1.0),
                                                 float4(0.0, 0.0, 1.0, 1.0)));
    noise1col -= 0.5;

    // 计算混合噪声颜色
    float4 blendednoisecol = (noise1col * g_Distort1Amount * uIntensity);

    // 计算采样偏移
    float2 sampleoffset = blendednoisecol.xy / (uScreenResolution - float2(0, 0)) * 0.4;
    float2 sampleoffset_r = sampleoffset * (1.0 + g_ChromaSpreadAmount);
    float2 sampleoffset_g = sampleoffset * (1.0 + (g_ChromaSpreadAmount * 0.5));
    float2 sampleoffset_b = sampleoffset * 1.0;

    // 应用色差失真
    float4 wobbledcol = float4(0, 0, 0, 1);
    wobbledcol.r = tex2D(uImage0, uv + sampleoffset_r).r;
    wobbledcol.g = tex2D(uImage0, uv + sampleoffset_g).g;
    wobbledcol.b = tex2D(uImage0, uv + sampleoffset_b).b;
    wobbledcol.a = 1.0;

    // 返回最终颜色
    float rate = 0.6;
    float brightness = 1.0 - (uv.y) * 0.1 - abs((uv.x) - 0.5) * 0.1;
    return lerp(wobbledcol, tex2D(uImage0, uv), 0.);
}

technique WaterDistortionTechnique
{
    pass P0
    {
        PixelShader = compile ps_3_0 DistortPS();
    }
};