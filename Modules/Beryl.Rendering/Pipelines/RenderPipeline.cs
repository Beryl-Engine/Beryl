// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)

using Beryl.Common;
using Beryl.Math;

namespace Beryl.Rendering.Pipelines;

/// <summary>
/// A Collection of render passes.
/// </summary>
public abstract class RenderPipeline
{
	/// <summary> The render passes used by the pipeline. </summary>
	public abstract RenderPass[] Passes { get; }

	/// <summary> Renders the pipeline. </summary>
	public void Render(in RenderFrame frame)
	{
		using var buffer = CommandBufferPool.Shared.RentAuto();
		buffer.Object.Begin();

		buffer.Object.SetFrameBuffer(ModuleManager.GetModule<RenderingModule>()!.Device.SwapchainFramebuffer);
		buffer.Object.SetConstantBuffer("Camera", frame.CameraBuffer);

		buffer.Object.ClearDepth(1.0f);
		buffer.Object.ClearColor(Color.Black);

		foreach (var pass in Passes)
			pass.Render(in frame, buffer.Object);

		buffer.Object.End();
		ModuleManager.GetModule<RenderingModule>()?.SubmitCommandBuffer(buffer.Object);
	}
}
