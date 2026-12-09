// Lit.slang
// Default shader that uses lighting information to drive pixel color.

import Beryl.Core;
import Beryl.Attributes;
import Beryl.Lighting.BlinnPhong;

#include "Beryl/Preprocessor.slang"

SHADER_ATTRIBUTES(
	[ShaderPass("Opaque")]
)

SHADER_PARAMETERS(
    [DefaultTexture("Assets/Defaults/White.png")]
    SampledTexture2D<float4> DiffuseMap;

    [DefaultFloat(1.0)]
    float Intensity;

    [DefaultFloat3(1, 1, 1)]
    float3 SpecularColor;

    [DefaultFloat(0.2)]
    float SpecularIntensity;

    [DefaultFloat(16)]
    float SpecularPower;
)

[Shader("vertex")]
VertexOutput Vertex(VertexInput i)
{
    VertexOutput o;

    float4 worldPos = mul(Object.ModelMatrix, float4(i.Position, 1.0));

    o.Position = mul(Camera.ProjectionMatrix, mul(Camera.ViewMatrix, worldPos));

    o.WorldPosition = worldPos.xyz;
    o.UV = i.UV;

    o.Normal = normalize(mul((float3x3)Object.ModelMatrix, i.Normal));

    return o;
}

[Shader("fragment")]
float4 Fragment(VertexOutput i) : SV_Target
{
    float3 normal = normalize(i.Normal);

    float3 viewDirection = normalize(Camera.WorldPosition - i.WorldPosition);

    float3 diffuseLighting;
    float3 specularLighting;

    CalculateLighting(i.WorldPosition, normal, viewDirection, Parameters.SpecularPower, diffuseLighting, specularLighting);

    float3 albedo = Parameters.DiffuseMap.Sample(i.UV).rgb;
    float3 ambientLighting = albedo * 0.4;
    float3 diffuseResult = albedo * diffuseLighting * Parameters.Intensity;
    float3 specularResult = Parameters.SpecularColor * specularLighting * Parameters.SpecularIntensity;

    return float4(ambientLighting + diffuseResult + specularResult, 1.0);
}
