// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)

using Beryl.Common.Standard;
using System.Runtime.CompilerServices;

namespace Beryl.RHI.Resources;

public readonly ref struct NamedBufferDescriptor(string name, uint size, BufferUsage usage) : IAlwaysHashable
{
	public readonly uint Size = size;
	public readonly BufferUsage Usage = usage;
	public readonly ReadOnlySpan<char> Name = name;

	/// <inheritdoc/>
	public override int GetHashCode()
	{
		int hash = unchecked(string.GetHashCode(Name));

		hash = hash * 31 + (int)Size;
		hash = hash * 31 + (int)Usage;

		return hash;
	}
}

public readonly ref struct BufferDescriptor(uint size, BufferUsage usage) : IAlwaysHashable
{
	public readonly uint Size = size;
	public readonly BufferUsage Usage = usage;

	/// <inheritdoc/>
	public override int GetHashCode() => HashCode.Combine(Size, Usage);
}

public readonly ref struct FramebufferDescriptor(ITextureView colorTarget, ITextureView? depthTarget = null, bool useDepth = false) : IAlwaysHashable
{
	public readonly ITextureView ColorTarget = colorTarget;
	public readonly ITextureView? DepthTarget = depthTarget;
	public readonly bool UseDepth = useDepth;

	/// <inheritdoc/>
	public override int GetHashCode()
	{
		var hash = new HashCode();
		hash.Add(RuntimeHelpers.GetHashCode(ColorTarget));
		hash.Add(DepthTarget is null ? 0 : RuntimeHelpers.GetHashCode(DepthTarget));
		hash.Add(UseDepth);
		return hash.ToHashCode();
	}
}

public readonly ref struct DepthInfo(bool writeDepth = true, ComparisonMode depthComparison = ComparisonMode.Less)
{
	public readonly bool WriteDepth = writeDepth;
	public readonly ComparisonMode DepthComparison = depthComparison;

	/// <inheritdoc/>
	public override int GetHashCode()
	{
		var hash = new HashCode();
		hash.Add(WriteDepth);
		hash.Add(DepthComparison);
		return hash.ToHashCode();
	}
}

public readonly ref struct BlendInfo(BlendOperation colorOperation = BlendOperation.Add, BlendFactor colorSourceFactor = BlendFactor.One, BlendFactor colorDestinationFactor = BlendFactor.Zero, BlendOperation alphaOperation = BlendOperation.Add, BlendFactor alphaSourceFactor = BlendFactor.One, BlendFactor alphaDestinationFactor = BlendFactor.Zero, bool enabled = false)
{
	public readonly bool Enabled = enabled;
	public readonly BlendOperation ColorOperation = colorOperation;
	public readonly BlendFactor ColorSourceFactor = colorSourceFactor;
	public readonly BlendFactor ColorDestinationFactor = colorDestinationFactor;
	public readonly BlendOperation AlphaOperation = alphaOperation;
	public readonly BlendFactor AlphaSourceFactor = alphaSourceFactor;
	public readonly BlendFactor AlphaDestinationFactor = alphaDestinationFactor;

	/// <inheritdoc/>
	public override int GetHashCode()
	{
		var hash = new HashCode();
		hash.Add(Enabled);
		hash.Add(ColorOperation);
		hash.Add(ColorSourceFactor);
		hash.Add(ColorDestinationFactor);
		hash.Add(AlphaOperation);
		hash.Add(AlphaSourceFactor);
		hash.Add(AlphaDestinationFactor);
		return hash.ToHashCode();
	}
}

public readonly ref struct ComputePipelineDescriptor(ShaderDescriptor shader, ReadOnlySpan<ShaderResourceGroup> resourceGroups) : IAlwaysHashable
{
	public readonly ShaderDescriptor Shader = shader;
	public readonly ReadOnlySpan<ShaderResourceGroup> ResourceGroups = resourceGroups;

	/// <inheritdoc/>
	public override int GetHashCode()
	{
		var hash = new HashCode();
		hash.Add(Shader.GetHashCode());
		foreach (ref readonly var group in ResourceGroups)
		{
			hash.Add(group.Set);
			foreach (var element in group.LayoutElements)
			{
				hash.Add(element.Name);
				hash.Add(element.Kind);
				hash.Add(element.Stages);
				hash.Add(element.Binding);
			}
		}

		return hash.ToHashCode();
	}
}

public readonly ref struct PipelineDescriptor(string passName, ShaderDescriptor vertShader, ShaderDescriptor fragShader, IFramebuffer output, ReadOnlySpan<ShaderResourceGroup> resourceGroups, CullingMode cullingMode = CullingMode.Back, DepthInfo depthInfo = default, BlendInfo blendInfo = default) : IAlwaysHashable
{
	public readonly string PassName = passName;
	public readonly ShaderDescriptor VertShader = vertShader;
	public readonly ShaderDescriptor FragShader = fragShader;
	public readonly IFramebuffer Output = output;
	public readonly ReadOnlySpan<ShaderResourceGroup> ResourceGroups = resourceGroups;
	public readonly CullingMode CullingMode = cullingMode;
	public readonly DepthInfo DepthInfo = depthInfo;
	public readonly BlendInfo BlendInfo = blendInfo;

	/// <inheritdoc/>
	public override int GetHashCode()
	{
		var hash = new HashCode();
		hash.Add(PassName);
		hash.Add(VertShader.GetHashCode());
		hash.Add(FragShader.GetHashCode());
		hash.Add(Output);
		hash.Add(CullingMode);
		hash.Add(DepthInfo.GetHashCode());
		hash.Add(BlendInfo.GetHashCode());
		foreach (ref readonly var group in ResourceGroups)
		{
			hash.Add(group.Set);
			foreach (var element in group.LayoutElements)
			{
				hash.Add(element.Name);
				hash.Add(element.Kind);
				hash.Add(element.Stages);
				hash.Add(element.Binding);
			}
		}

		return hash.ToHashCode();
	}
}

public readonly ref struct SamplerDescriptor(Sampler sampler) : IAlwaysHashable
{
	public readonly Sampler Sampler = sampler;

	/// <inheritdoc/>
	public override int GetHashCode()
	{
		unchecked
		{
			int hash = 17;
			hash = hash * 31 + (int)Sampler.Filter;
			hash = hash * 31 + (int)Sampler.WrapU;
			hash = hash * 31 + (int)Sampler.WrapV;
			return hash;
		}
	}
}

public readonly ref struct TextureDescriptor(uint width, uint height, TextureFormat format, ReadOnlySpan<byte> data, Guid? resourceID = null) : IAlwaysHashable
{
	public readonly Guid? ResourceID = resourceID;

	public readonly uint Width = width;
	public readonly uint Height = height;
	public readonly TextureFormat Format = format;
	public readonly ReadOnlySpan<byte> Data = data;

	/// <inheritdoc/>
	public override int GetHashCode()
	{
		if (ResourceID is Guid id)
			return id.GetHashCode();

		unchecked
		{
			int hash = 17;
			hash = hash * 31 + (int)Width;
			hash = hash * 31 + (int)Height;
			hash = hash * 31 + (int)Format;
			foreach (byte b in Data)
				hash = hash * 31 + b;
			return hash;
		}
	}
}

public readonly ref struct TextureViewDescriptor(ITexture texture) : IAlwaysHashable
{
	public readonly ITexture Texture = texture;

	/// <inheritdoc/>
	public override int GetHashCode() => RuntimeHelpers.GetHashCode(Texture);
}

public readonly struct ResourceLayoutElementDescription(string name, ResourceKind kind, ShaderStages stages, uint? binding = null)
{
	public readonly string Name = name;
	public readonly ResourceKind Kind = kind;
	public readonly ShaderStages Stages = stages;
	public readonly uint? Binding = binding;
}

public readonly ref struct ResourceLayoutDescriptor(ReadOnlySpan<ResourceLayoutElementDescription> elements) : IAlwaysHashable
{
	public readonly ReadOnlySpan<ResourceLayoutElementDescription> Elements = elements;

	/// <inheritdoc/>
	public int Hash => GetHashCode();

	/// <inheritdoc/>
	public override int GetHashCode()
	{
		var hash = new HashCode();
		foreach (ref readonly var element in Elements)
		{
			hash.Add(element.Name);
			hash.Add(element.Kind);
			hash.Add(element.Stages);
			hash.Add(element.Binding);
		}
		return hash.ToHashCode();
	}
}

public readonly ref struct ResourceDescriptor(IResourceLayout layout, ReadOnlySpan<IBindableResource> boundResources) : IAlwaysHashable
{
	public readonly IResourceLayout Layout = layout;
	public readonly ReadOnlySpan<IBindableResource> BoundResources = boundResources;

	/// <inheritdoc/>
	public override int GetHashCode()
	{
		var hash = new HashCode();
		hash.Add(Layout);
		foreach (IBindableResource resource in BoundResources)
			hash.Add(resource);

		return hash.ToHashCode();
	}
}

public readonly ref struct ShaderDescriptor(ReadOnlySpan<byte> bytecode, ShaderStages stage, Guid? resourceID = null) : IAlwaysHashable
{
	public readonly Guid? ResourceID = resourceID;

	public readonly ReadOnlySpan<byte> Bytecode = bytecode;
	public readonly ShaderStages Stage = stage;

	/// <inheritdoc/>
	public override int GetHashCode()
	{
		if (ResourceID is Guid id)
			return HashCode.Combine(id, Stage);

		var hash = new HashCode();

		hash.Add(Stage);
		hash.Add(Bytecode.Length);

		if (!Bytecode.IsEmpty)
		{
			hash.Add(Bytecode[0]);
			hash.Add(Bytecode[^1]);

			if (Bytecode.Length > 16)
			{
				hash.Add(Bytecode[8]);
				hash.Add(Bytecode[^9]);
			}
		}

		return hash.ToHashCode();
	}
}
