sampler uImage0 : register(s0);
sampler uImage1 : register(s1);
sampler uImage2 : register(s2);
sampler uImage3 : register(s3);
float3 uColor;
float3 uSecondaryColor;
float3 uThirdColor;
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

float GetHeight(float2 coords) {
    float4 c = tex2D(uImage0, coords);
    return dot(c.rgb, float3(0.299, 0.587, 0.114)) * c.a;
}

float4 MainPS(float2 coords : TEXCOORD0, float4 vertColor : COLOR0) : COLOR0{
    // 1. 获取原图颜色与剔除透明像素
    float4 baseColor = tex2D(uImage0, coords);
    if (baseColor.a < 0.01) {
        return baseColor;
    }

    // 2. 生成法线
    float2 offset = 2.0 / uImageSize1;
    float depth = 4.0;
    float L = GetHeight(coords + float2(-offset.x, 0));
    float R = GetHeight(coords + float2(offset.x, 0));
    float U = GetHeight(coords + float2(0, -offset.y));
    float D = GetHeight(coords + float2(0, offset.y));
    float dX = (L - R) * 0.5;
    float dY = (U - D) * 0.5;
    float3 normal = normalize(float3(dX, dY, 1.0 / depth));


    // ==========================================
    // 3. 计算局部 UV (Local UV) 修复多帧衰减 Bug
    // ==========================================
    // coords.y * uImageSize1.y 算出当前像素在整张大图中的实际 Y 像素坐标
    // 减去当前帧的顶部 Y 坐标 (uSourceRect.y)
    // 最后除以当前帧的高度 (uSourceRect.w)，得到当前帧内 0.0(顶) 到 1.0(底) 的局部 Y
    float localY = (coords.y * uImageSize1.y - uSourceRect.y) / uSourceRect.w;

    // 为了防止计算误差导致溢出，限制在 0-1 之间
    localY = saturate(localY);

    float falloffPower = 1.5;

    // 使用修复后的 localY 计算衰减
    float bottomAtten = pow(localY, falloffPower);
    float topAtten = pow(1.0 - localY * 0.8f, falloffPower);


    // ==========================================
    // 3. 设置光照参数 (三光源配置)
    // ==========================================
    float3 viewDir = normalize(float3(0.0, 0.0, 1.0)); // 玩家视线

    // 【光源 1】 环境光
    //float3 ambientLight = uThirdColor;
    // 第一段：上半部分 (localY 从 0.0 到 0.5)。从白色平滑过渡到黑色
    float3 topAmbient = lerp(float3(1.0, 1.0, 1.0), float3(0.0, 0.0, 0.0), saturate(smoothstep(-0.1, 0.2, localY)));

    // 第二段：下半部分 (localY 从 0.5 到 1.0)。从黑色平滑过渡到红色
    float3 bottomAmbient = lerp(float3(0.0, 0.0, 0.0), float3(1.0, 0.07, 0.07), saturate(smoothstep(0.4, 0.6, localY)));

    // 环境光基础强度系数 (防止顶部的纯白色把贴图直接过曝变成一片白)
    float ambientIntensity = 0.6;

    // 将上下两段相加。因为不处于自己区间的那一半会被 saturate 压成黑色(0,0,0)，所以相加非常安全
    float3 ambientLight = (topAmbient + bottomAmbient) * ambientIntensity;


    // 【光源 2】 底部光源
    float3 bottomLightDir = normalize(float3(0.0, 1.0, 0.6));
    float3 bottomLightColor = uColor;
    // 【光源 3】 顶部光源
    float3 topLightDir = normalize(float3(0.0, -1.0, 0.4));
    float3 topLightColor = uSecondaryColor;


    // ==========================================
    // 5. 计算漫反射 (Diffuse) 并乘上衰减系数
    // ==========================================
    float diffBottom = saturate(dot(normal, bottomLightDir)) * bottomAtten;
    float diffTop = saturate(dot(normal, topLightDir)) * topAtten;


    // ==========================================
    // 6. 计算带有【色相偏移】的高光 (Specular)
    // ==========================================

    // --- 顶部高光 (保持原样) ---
    float3 halfTop = normalize(topLightDir + viewDir);
    float specTopIntensity = pow(saturate(dot(normal, halfTop)), 16.0) * topAtten;
    float3 finalTopSpec = topLightColor * specTopIntensity * 0.3;

    // --- 底部高光 (色相偏移逻辑) ---
    float3 halfBottom = normalize(bottomLightDir + viewDir);
    float specBottomIntensity = pow(saturate(dot(normal, halfBottom)), 16.0) * bottomAtten;

    // 核心逻辑：利用 lerp 进行平滑过渡。
    // 如果高光强度(specBottomIntensity)接近 1，颜色就越接近黄色(1.0, 0.9, 0.0)。
    // 如果高光强度接近 0，颜色就退回默认的 bottomLightColor(通常是红色)。
    float3 bottomSpecColor = lerp(bottomLightColor, float3(1.0, 0.9, 0.0), specBottomIntensity);

    // 用偏移后的颜色计算最终高光，为了让高光更醒目，这里我稍微提高了高光系数 (0.6 -> 0.8)
    float3 finalBottomSpec = bottomSpecColor * specBottomIntensity * 0.8;


    // ==========================================
    // 7. 最终颜色合成
    // ==========================================
    float3 totalDiffuse = ambientLight + (bottomLightColor * diffBottom) + (topLightColor * diffTop);
    float3 totalSpecular = finalBottomSpec + finalTopSpec;

    float3 finalColor = baseColor.rgb * totalDiffuse + totalSpecular;

    return float4(lerp(baseColor.rgb, finalColor, uIntensity), baseColor.a) * vertColor;
}

technique Technique1{
    pass P0 {
        PixelShader = compile ps_3_0 MainPS();
    }
}