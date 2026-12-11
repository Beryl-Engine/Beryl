// TestCompute.slang
// Debugging Compute stuff

import Beryl.Core;
import Beryl.Attributes;

#include "Beryl/Preprocessor.slang"

SHADER_ATTRIBUTES()
SHADER_PARAMETERS()

RWStructuredBuffer<float> Results;

[Shader("compute")]
[NumThreads(64, 1, 1)]
void Compute(uint3 id: SV_DispatchThreadID)
{
    Results[id.x] *= 2;
}
