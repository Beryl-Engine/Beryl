// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)

using Beryl.Common;
using Beryl.Math;
using Beryl.RHI;
using Beryl.RHI.Resources;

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
		IFramebuffer swapchain = ModuleManager.GetModule<RenderingModule>()!.Device.SwapchainFramebuffer;
		IFramebuffer scene = frame.Target ?? swapchain;

		using var buffer = CommandBufferPool.Shared.RentAuto();
		buffer.Object.Begin();

		IFramebuffer currentTarget = scene;
		buffer.Object.SetFrameBuffer(currentTarget);
		buffer.Object.SetConstantBuffer("Camera", frame.CameraBuffer);
		Clear(buffer.Object);

		bool swapchainCleared = scene == swapchain;

		foreach (var pass in Passes)
		{
			IFramebuffer target = pass.RenderToSwapchain ? swapchain : scene;
			if (target != currentTarget)
			{
				currentTarget = target;
				buffer.Object.SetFrameBuffer(target);

				if (!swapchainCleared)
				{
					Clear(buffer.Object);
					swapchainCleared = true;
				}
			}

			pass.Render(in frame, buffer.Object);
		}

		buffer.Object.End();
		ModuleManager.GetModule<RenderingModule>()?.SubmitCommandBuffer(buffer.Object);
	}

	private static void Clear(ICommandBuffer buffer)
	{
		buffer.ClearDepth(1.0f);
		buffer.ClearColor(Color.Black);
	}
}
