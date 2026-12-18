// Grid.slang
// Procedural world-space editor grid.

import Beryl.Core;
import Beryl.Attributes;

#include "Beryl/Preprocessor.slang"

SHADER_ATTRIBUTES(
    [ShaderPass("Opaque")]
    [CullMode(CullingMode::None)]
    [DepthWrite(DepthWriteMode::Off)]
    [DepthTest(DepthTestMode::LessOrEqual)]

    [BlendOperation(BlendOperation::Add, BlendOperation::Add)]
    [BlendFactors(BlendFactor::SrcAlpha, BlendFactor::OneMinusSrcAlpha, BlendFactor::One, BlendFactor::OneMinusSrcAlpha)]
)

SHADER_PARAMETERS(
    [DefaultFloat(1.0)]
    float CellSize;

    [DefaultFloat(10.0)]
    float MajorLineEvery;

    [DefaultFloat(1)]
    float LineWidth;

    [DefaultFloat4(0.5, 0.52, 0.58, 0.95)]
    float4 LineColor;

    [DefaultFloat4(0.5, 0.52, 0.58, 0.95)]
    float4 MajorLineColor;

    [DefaultFloat4(0.949, 0.4275, 0.3882, 1.0)]
    float4 XAxisColor;

    [DefaultFloat4(0.3882, 0.4353, 0.9490, 1.0)]
    float4 ZAxisColor;

    [DefaultFloat(150.0)]
    float FadeDistance;
)

[Shader("vertex")]
VertexOutput Vertex(VertexInput i)
{
    VertexOutput o;

    float4 worldPosition = mul(Object.ModelMatrix, float4(i.Position, 1.0));

    o.Position = mul(Camera.ProjectionMatrix, mul(Camera.ViewMatrix, worldPosition));
    o.Normal = float3(0.0, 1.0, 0.0);
    o.UV = i.UV;
    o.WorldPosition = worldPosition.xyz;

    return o;
}

float GridLine(float2 coord, float width)
{
    float2 derivatives = max(fwidth(coord), float2(0.0001, 0.0001));
    float2 distance = abs(frac(coord - 0.5) - 0.5) / derivatives;
    float lineDistance = min(distance.x, distance.y);
    return saturate(1.0 - lineDistance / width);
}

float4 OverColor(float4 destination, float4 source)
{
    float alpha = source.a + destination.a * (1.0 - source.a);
    if (alpha <= 0.0)
        return float4(0.0);

    float3 rgb = (source.rgb * source.a + destination.rgb * destination.a * (1.0 - source.a)) / alpha;
    return float4(rgb, alpha);
}

[Shader("fragment")]
float4 Fragment(VertexOutput i) : SV_Target
{
    float2 position = i.WorldPosition.xz / Parameters.CellSize;

    float minor = GridLine(position, Parameters.LineWidth);
    float major = GridLine(position / Parameters.MajorLineEvery, Parameters.LineWidth);

    float2 axisDerivatives = max(fwidth(i.WorldPosition.xz), float2(0.0001, 0.0001));
    float xAxisDistance = abs(i.WorldPosition.z) / axisDerivatives.y;
    float zAxisDistance = abs(i.WorldPosition.x) / axisDerivatives.x;
    float xAxis = saturate(1.0 - xAxisDistance / Parameters.LineWidth);
    float zAxis = saturate(1.0 - zAxisDistance / Parameters.LineWidth);

    float4 color = float4(0.0);
    color = OverColor(color, float4(Parameters.LineColor.rgb, Parameters.LineColor.a * minor * 0.35));
    color = OverColor(color, float4(Parameters.MajorLineColor.rgb, Parameters.MajorLineColor.a * major));
    color = OverColor(color, float4(Parameters.XAxisColor.rgb, Parameters.XAxisColor.a * xAxis));
    color = OverColor(color, float4(Parameters.ZAxisColor.rgb, Parameters.ZAxisColor.a * zAxis));

    float cameraDistance = length(Camera.WorldPosition - i.WorldPosition);
    float fade = saturate(1.0 - cameraDistance / Parameters.FadeDistance);
    color.a *= fade * fade;

    if (color.a <= 0.001)
        discard;

    return color;
}
