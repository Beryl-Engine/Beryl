// Text.slang
// Screen-space GUI text shader.

import Beryl.Core;
import Beryl.Attributes;

#include "Beryl/Preprocessor.slang"

SHADER_ATTRIBUTES(
    [ShaderPass("GUI")]
    [CullMode(CullingMode::None)]
    [DepthWrite(DepthWriteMode::Off)]
    [DepthTest(DepthTestMode::Always)]

    [BlendOperation(BlendOperation::Add, BlendOperation::Add)]
    [BlendFactors(BlendFactor::SrcAlpha, BlendFactor::OneMinusSrcAlpha, BlendFactor::One, BlendFactor::OneMinusSrcAlpha)]
)

SHADER_PARAMETERS(
    [DefaultTexture("Assets/Defaults/White.png")]
    SampledTexture2D<float4> Image;

    [DefaultFloat4(1, 1, 1, 1)]
    float4 Color;

    [DefaultFloat2(1, 1)]
    float2 ViewportSize;

    [DefaultFloat2(1, 1)]
    float2 CoordinateScale;

    [DefaultFloat(1)]
    float SdfScale;

    [DefaultFloat(0)]
    float SdfBias;
)

[Shader("vertex")]
VertexOutput Vertex(VertexInput i)
{
    float2 pixelPosition = i.Position.xy * Parameters.CoordinateScale;
    float2 clipPosition = float2(pixelPosition.x / Parameters.ViewportSize.x * 2.0 - 1.0, 1.0 - pixelPosition.y / Parameters.ViewportSize.y * 2.0);

    VertexOutput o;
    o.Position = float4(clipPosition, 0.0, 1.0);
    o.UV = i.UV;
    o.Normal = float3(0.0);
    o.WorldPosition = float3(0.0);
    return o;
}

[Shader("fragment")]
float4 Fragment(VertexOutput i) : SV_Target
{
    float alpha = saturate(Parameters.Image.Sample(i.UV).r * Parameters.SdfScale + Parameters.SdfBias);
    return float4(Parameters.Color.rgb, Parameters.Color.a * alpha);
}
