// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)

using Beryl.Math;
using Beryl.RHI.Resources;

namespace Beryl.Rendering;

/// <summary>
/// Contains information about the rendering frame.
/// </summary>
public readonly ref struct RenderFrame
{
	public Matrix4x4 View { get; init; }
	public Matrix4x4 Projection { get; init; }
	public ReadOnlySpan<byte> CameraBuffer { get; init; }
	public ReadOnlySpan<(IClientRenderable Renderable, Matrix4x4 Transform)> Renderables { get; init; }

	/// <summary> The framebuffer to render the camera view to, or <see langword="null"/> to use the swapchain. </summary>
	public IFramebuffer? Target { get; init; }
}
