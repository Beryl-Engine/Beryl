// TestCompute.slang
// Debugging Compute stuff

import Beryl.Core;
import Beryl.Attributes;

#include "Beryl/Preprocessor.slang"

SHADER_ATTRIBUTES()
SHADER_PARAMETERS(
    RWStructuredBuffer<float> Results;
)

[Shader("compute")]
[NumThreads(64, 1, 1)]
void Compute(uint3 id: SV_DispatchThreadID)
{
    Parameters.Results[id.x] = id.x * 2.0;
}
