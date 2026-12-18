// Gizmo.slang
// Unlit editor gizmo shader that always draws on top.

import Beryl.Core;
import Beryl.Attributes;

#include "Beryl/Preprocessor.slang"

SHADER_ATTRIBUTES(
    [ShaderPass("Opaque")]
    [CullMode(CullingMode::None)]
    [DepthWrite(DepthWriteMode::Off)]
    [DepthTest(DepthTestMode::Always)]

    [BlendOperation(BlendOperation::Add, BlendOperation::Add)]
    [BlendFactors(BlendFactor::SrcAlpha, BlendFactor::OneMinusSrcAlpha, BlendFactor::One, BlendFactor::OneMinusSrcAlpha)]
)

SHADER_PARAMETERS(
    [DefaultFloat4(1, 1, 1, 1)]
    float4 Color;
)

[Shader("vertex")]
VertexOutput Vertex(VertexInput i)
{
    VertexOutput o;

    float4 worldPosition = mul(Object.ModelMatrix, float4(i.Position, 1.0));

    o.Position = mul(Camera.ProjectionMatrix, mul(Camera.ViewMatrix, worldPosition));
    o.Normal = float3(0.0);
    o.UV = i.UV;
    o.WorldPosition = worldPosition.xyz;

    return o;
}

[Shader("fragment")]
float4 Fragment(VertexOutput i) : SV_Target
{
    return Parameters.Color;
}
