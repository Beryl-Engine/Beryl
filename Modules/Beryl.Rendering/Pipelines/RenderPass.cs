// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)

using Beryl.RHI;

namespace Beryl.Rendering.Pipelines;

/// <summary>
/// Render instructions for a step in the rendering pipeline.
/// </summary>
public abstract class RenderPass
{
	/// <summary> The <see cref="RenderPipeline"/> that owns this <see cref="RenderPass"/>. </summary>
	public RenderPipeline Pipeline { get; init; } = null!;

	/// <summary> Performs rendering operations. </summary>
	/// <remarks> This method is called by <see cref="RenderPass.Execute(in RenderFrame)"/>. </remarks>
	public abstract void Render(in RenderFrame frame, ICommandBuffer buffer);
}
