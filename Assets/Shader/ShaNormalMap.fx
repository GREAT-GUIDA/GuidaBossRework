sampler uImage0 : register(s0);
sampler uImage1 : register(s1);
sampler uImage2 : register(s2);
sampler uImage3 : register(s3);
float3 uColor;
float3 uSecondaryColor;
float2 uScreenResolution;
float2 uScreenPosition;
float2 uTargetPosition;
float2 uDirection;
float uOpacity;
float uTime;
float uIntensity;
float uProgress;
float2 uImageSize1;
float2 uImageSize2;
float2 uImageSize3;
float2 uImageOffset;
float uSaturation;
float4 uSourceRect;
float2 uZoom;
float2 uVelocity;

// 计算亮度和高度
float GetHeight(float2 coords) {
    float4 c = tex2D(uImage0, coords);
    // 乘上 c.a 让边缘平滑过渡
    return dot(c.rgb, float3(0.299, 0.587, 0.114)) * c.a;
}

float4 MainPS(float2 coords : TEXCOORD0, float4 vertColor : COLOR0) : COLOR0{
    float4 baseColor = tex2D(uImage0, coords);

    // 透明像素直接略过，保持原图形状
    if (baseColor.a < 0.01) {
        return baseColor;
    }

    // 固定 2 个像素的 UV 偏移量 (需要在 C# 传入 uImageSize1)
    float2 offset = 2.0 / uImageSize1;

    // 法线强度控制 (Z轴深度)。可以利用 uIntensity 从外部动态传值，这里默认写死 4.0
    float depth = 4.0;

    // 采样十字方向的高度
    float L = GetHeight(coords + float2(-offset.x, 0));
    float R = GetHeight(coords + float2(offset.x, 0));
    float U = GetHeight(coords + float2(0, -offset.y));
    float D = GetHeight(coords + float2(0, offset.y));

    // 计算 X 轴和 Y 轴的斜率
    float dX = (L - R) * 0.5;
    float dY = (U - D) * 0.5;

    // 构建并归一化 3D 法线。此时 normal 的范围是 [-1.0, 1.0]
    float3 normal = normalize(float3(dX, dY, 1.0 / depth));

    // --- 关键步骤：将法线映射为颜色 ---
    // (-1 * 0.5 + 0.5 = 0)
    // ( 1 * 0.5 + 0.5 = 1)
    // ( 0 * 0.5 + 0.5 = 0.5)  <- 平坦区域的法线 (0, 0, 1) 会变成 (0.5, 0.5, 1.0)，也就是经典的浅蓝色
    float3 normalMapColor = normal * 0.5 + 0.5;

    // 返回法线颜色，同时保留原图的透明度和顶点的色彩变化
    return float4(normalMapColor, baseColor.a) * vertColor;
}

technique Technique1{
    pass P0 {
        PixelShader = compile ps_3_0 MainPS();
    }
}