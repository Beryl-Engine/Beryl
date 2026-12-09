// Rect.slang
// Screen-space GUI rectangle shader.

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
    [DefaultFloat4(1, 1, 1, 1)]
    float4 Color;

	[DefaultFloat2(1, 1)]
    float2 RectPosition;

	[DefaultFloat2(1, 1)]
    float2 RectSize;

	[DefaultFloat4(0, 0, 0, 0)]
    float4 CornerRadii;

	[DefaultFloat4(0, 0, 0, 0)]
    float4 OutlineColor;

	[DefaultFloat(0)]
    float OutlineWidth;

	[DefaultFloat2(1, 1)]
    float2 ViewportSize;

	[DefaultFloat2(1, 1)]
    float2 CoordinateScale;
)

[Shader("vertex")]
VertexOutput Vertex(VertexInput i)
{
    float2 corner = i.Position.xy;
    float2 pixelPosition = Parameters.RectPosition + corner * Parameters.RectSize;
    float2 clipPosition = float2(pixelPosition.x / Parameters.ViewportSize.x * 2.0 - 1.0, 1.0 - pixelPosition.y / Parameters.ViewportSize.y * 2.0);

    VertexOutput o;
    o.Position = float4(clipPosition, 0.0, 1.0);
    o.UV = corner;
    o.Normal = float3(0.0);
    o.WorldPosition = float3(0.0);
    return o;
}

[Shader("fragment")]
float4 Fragment(VertexOutput i) : SV_Target
{
    float2 size = Parameters.RectSize / Parameters.CoordinateScale;
    float maxRadius = min(size.x, size.y) * 0.5;
    float4 radii = clamp(Parameters.CornerRadii, float4(0.0), float4(maxRadius));
    float2 p = (i.UV - 0.5) * size;
    float radius = p.x < 0.0 ? (p.y < 0.0 ? radii.x : radii.w) : (p.y < 0.0 ? radii.y : radii.z);
    float2 q = abs(p) - size * 0.5 + radius;
    float distance = length(max(q, 0.0)) + min(max(q.x, q.y), 0.0) - radius;
    float edgeWidth = max(fwidth(distance), 0.0001);
    float coverage = saturate(0.5 - distance / edgeWidth);

    if (radius <= 0.0)
        coverage = 1.0;

    if (coverage <= 0.0)
        discard;

    float4 result = float4(Parameters.Color.rgb, Parameters.Color.a * coverage);
    float outlineWidth = clamp(Parameters.OutlineWidth, 0.0, maxRadius);

    if (outlineWidth > 0.0 && Parameters.OutlineColor.a > 0.0)
    {
        float innerCoverage = saturate(0.5 - (distance + outlineWidth) / edgeWidth);
        float outlineCoverage = max(coverage - innerCoverage, 0.0);
        float4 outline = float4(Parameters.OutlineColor.rgb, Parameters.OutlineColor.a * outlineCoverage);
        float alpha = outline.a + result.a * (1.0 - outline.a);

        if (alpha > 0.0)
            result = float4((outline.rgb * outline.a + result.rgb * result.a * (1.0 - outline.a)) / alpha, alpha);
    }

    return result;
}
