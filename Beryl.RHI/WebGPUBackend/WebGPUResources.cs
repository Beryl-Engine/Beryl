// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)

using Beryl.RHI.Resources;
using WebGpuSharp;

namespace Beryl.RHI.WebGPUBackend;

// WebGPUSharp owns native references through managed handles. Clear them on disposal;
// buffers and textures additionally destroy their GPU storage explicitly.

internal sealed class WebGPUFramebuffer : IFramebuffer
{
	private readonly WebGPUDevice? device;
	private readonly TextureView? colorView;
	private readonly TextureView? depthView;
	private readonly WebGpuSharp.Texture? ownedDepthTexture;
	private readonly WebGpuSharp.TextureFormat format;

	internal WebGPUFramebuffer(WebGPUDevice device) => this.device = device;

	internal WebGPUFramebuffer(TextureView colorView, TextureView? depthView, WebGpuSharp.TextureFormat format, WebGpuSharp.Texture? ownedDepthTexture = null)
	{
		this.colorView = colorView;
		this.depthView = depthView;
		this.format = format;
		this.ownedDepthTexture = ownedDepthTexture;
	}

	internal TextureView ColorView => colorView ?? device!.GetCurrentView();
	internal TextureView? DepthView => depthView ?? device?.DepthView;
	internal bool HasDepth => DepthView != null;
	internal WebGpuSharp.TextureFormat Format => device?.SurfaceFormat ?? format;

	/// <inheritdoc/>
	public void Dispose()
	{
		device?.ReleaseCurrentTexture();
		ownedDepthTexture?.Destroy();
	}
}

internal sealed class WebGPUShader(ShaderModule resource) : IShader
{
	internal ShaderModule Resource { get; private set; } = resource;

	/// <inheritdoc/>
	public void Dispose() => Resource = null!;
}

internal sealed class WebGPUBuffer(WebGpuSharp.Buffer resource, uint size) : IBuffer
{
	internal WebGpuSharp.Buffer Resource { get; private set; } = resource;

	/// <inheritdoc/>
	public uint SizeInBytes { get; } = size;

	/// <inheritdoc/>
	public void Dispose()
	{
		Resource?.Destroy();
		Resource = null!;
	}
}

internal sealed class WebGPUTexture(Texture resource, WebGpuSharp.TextureFormat format, uint width, uint height) : ITexture
{
	internal Texture Resource { get; private set; } = resource;
	internal WebGpuSharp.TextureFormat Format { get; } = format;
	internal uint Width { get; } = width;
	internal uint Height { get; } = height;

	/// <inheritdoc/>
	public void Dispose()
	{
		Resource?.Destroy();
		Resource = null!;
	}
}

internal sealed class WebGPUTextureView(TextureView resource, WebGpuSharp.TextureFormat format, uint width, uint height) : ITextureView
{
	internal TextureView Resource { get; private set; } = resource;
	internal WebGpuSharp.TextureFormat Format { get; } = format;
	internal uint Width { get; } = width;
	internal uint Height { get; } = height;

	/// <inheritdoc/>
	public void Dispose() => Resource = null!;
}

internal sealed class WebGPUSampler(WebGpuSharp.Sampler resource) : ISampler
{
	internal WebGpuSharp.Sampler Resource { get; private set; } = resource;

	/// <inheritdoc/>
	public void Dispose() => Resource = null!;
}

internal sealed class WebGPUResourceLayout(BindGroupLayout resource, uint[] bindings) : IResourceLayout
{
	internal BindGroupLayout Resource { get; private set; } = resource;
	internal uint[] Bindings { get; } = bindings;

	/// <inheritdoc/>
	public void Dispose() => Resource = null!;
}

internal sealed class WebGPUResourceSet(BindGroup resource) : IResourceSet
{
	internal BindGroup Resource { get; private set; } = resource;

	/// <inheritdoc/>
	public void Dispose() => Resource = null!;
}

internal sealed class WebGPUPipeline(RenderPipeline resource) : IPipeline
{
	internal RenderPipeline Resource { get; private set; } = resource;

	/// <inheritdoc/>
	public void Dispose() => Resource = null!;
}

internal sealed class WebGPUComputePipeline(ComputePipeline resource) : IComputePipeline
{
	internal ComputePipeline Resource { get; private set; } = resource;

	/// <inheritdoc/>
	public void Dispose() => Resource = null!;
}
