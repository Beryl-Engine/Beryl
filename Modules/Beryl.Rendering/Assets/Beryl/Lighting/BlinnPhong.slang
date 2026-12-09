// BlinnPhong.slang
// Provides helpers for lighting with the Blinn-Phong Model. (https://en.wikipedia.org/wiki/Blinn%E2%80%93Phong_reflection_model)

import Beryl.Core;

module BlinnPhong;

/// @brief Calculates the contribution of a single Light.
public void CalculateLight(Light light, float3 worldPosition, float3 normal, float3 viewDirection, float specularPower, out float3 diffuse, out float3 specular)
{
    float3 toLight = light.Position - worldPosition;

    float distanceSquared = max(dot(toLight, toLight), 0.0001);
    float3 lightDirection = normalize(toLight);

    float attenuation = 1.0 / distanceSquared;

    // Diffuse
    float NdotL = max(dot(normal, lightDirection), 0.0);
    diffuse = light.Color * NdotL * attenuation;

    // Specular
    float3 halfDirection = normalize(lightDirection + viewDirection);
    float specularAngle = max(dot(normal, halfDirection), 0.0);
    float specularFactor = pow(specularAngle, specularPower);
    specularFactor *= step(0.0001, NdotL);

    specular = light.Color * specularFactor * attenuation;
}

/// @brief Accumulates lighting from all lights affecting an object.
public void CalculateLighting(float3 worldPosition, float3 normal, float3 viewDirection, float specularPower, out float3 diffuseLighting, out float3 specularLighting)
{
    diffuseLighting = float3(0.0, 0.0, 0.0);
    specularLighting = float3(0.0, 0.0, 0.0);

    [unroll]
    for (uint lightIndex = 0; lightIndex < Object.Lights.getCount(); lightIndex++)
    {
        Light light = Object.Lights[lightIndex];

        float3 diffuse;
        float3 specular;

        CalculateLight(
            light,
            worldPosition,
            normal,
            viewDirection,
            specularPower,
            diffuse,
            specular
        );

        diffuseLighting += diffuse;
        specularLighting += specular;
    }
}
