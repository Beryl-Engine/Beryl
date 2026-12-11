// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)

using Beryl.Common;
using Beryl.Common.Resources;
using Beryl.Common.Resources.DefaultProvider;
using Beryl.Common.Utility;
using Beryl.Rendering.Resources.Caches;
using Beryl.RHI;
using Beryl.RHI.Resources;
using SlangShaderSharp;
using System.Collections.Immutable;
using System.Runtime.InteropServices;
using System.Text;

namespace Beryl.Rendering.Resources;

/// <summary>
/// Represents a compiled GPU program.
/// </summary>
public class Shader : Resource
{
	/// <summary> The <see cref="IShaderDefaultsProvider"/> used by shaders. </summary>
	/// <remarks> Defaults to <see cref="Rendering.ShaderDefaultsProvider"/>. </remarks>
	public static IShaderDefaultsProvider DefaultsProvider { get; } = new ShaderDefaultsProvider();

	/// <summary> The name of the shader's pass. </summary>
	public string Pass { get; internal set; } = "None";

	/// <summary> The name of the shader. This is used to import this shader. </summary>
	public string Name { get; internal set; }

	/// <summary> The shader's raw Slang source. </summary>
	/// <remarks> Setting this value will recompile the shader and is a heavy operation. </remarks>
	public string Source
	{
		get => field;
		set
		{

			try
			{
				SlangCompilationResult comp = ShaderBaker.SlangToSpirV(value, Name);
				StageBytecode = comp.Stages.ToImmutableDictionary(kvp => ToShaderStage(kvp.Key), kvp => kvp.Value);

				foreach (var attribute in comp.ShaderAttributes)
				{
					if (attribute.Name == "ShaderPass")
						Pass = attribute.GetArgumentValueString(0);

					if (attribute.Name == "CullMode")
					{
						if (Enum.IsDefined(typeof(CullingMode), attribute.GetArgumentValueInt(0)))
							CullingMode = (CullingMode)attribute.GetArgumentValueInt(0);
						else
							BerylConsole.Warning($"Unsupported culling mode '{attribute.GetArgumentValueInt(0)}'.");
					}

					if (attribute.Name == "DepthWrite")
					{
						int mode = attribute.GetArgumentValueInt(0);

						if (mode == 1)
							DepthWrite = true;
						else if (mode == 0)
							DepthWrite = false;
						else
							BerylConsole.Warning($"Unsupported depth write mode '{mode}'.");
					}

					if (attribute.Name == "DepthTest")
					{
						if (Enum.IsDefined(typeof(ComparisonMode), attribute.GetArgumentValueInt(0)))
							DepthComparison = (ComparisonMode)attribute.GetArgumentValueInt(0);
						else
							BerylConsole.Warning($"Unsupported depth test mode '{attribute.GetArgumentValueInt(0)}'.");
					}

					if (attribute.Name == "BlendOperation")
					{
						if (TryParseBlendOperation(attribute.GetArgumentValueInt(0), out BlendOperation colorOperation))
						{
							ColorBlendOperation = colorOperation;
							BlendEnabled = true;
						}

						if (TryParseBlendOperation(attribute.GetArgumentValueInt(1), out BlendOperation alphaOperation))
						{
							AlphaBlendOperation = alphaOperation;
							BlendEnabled = true;
						}
					}

					if (attribute.Name == "BlendFactors")
					{
						if (TryParseBlendFactor(attribute.GetArgumentValueInt(0), out BlendFactor colorSourceFactor))
						{
							ColorSourceBlendFactor = colorSourceFactor;
							BlendEnabled = true;
						}

						if (TryParseBlendFactor(attribute.GetArgumentValueInt(1), out BlendFactor colorDestinationFactor))
						{
							ColorDestinationBlendFactor = colorDestinationFactor;
							BlendEnabled = true;
						}

						if (TryParseBlendFactor(attribute.GetArgumentValueInt(2), out BlendFactor alphaSourceFactor))
						{
							AlphaSourceBlendFactor = alphaSourceFactor;
							BlendEnabled = true;
						}

						if (TryParseBlendFactor(attribute.GetArgumentValueInt(3), out BlendFactor alphaDestinationFactor))
						{
							AlphaDestinationBlendFactor = alphaDestinationFactor;
							BlendEnabled = true;
						}
					}
				}

				var resources = new List<ShaderResource>();
				MaterialParameters = ImmutableArray<ShaderParameter>.Empty;

				foreach (var resource in comp.Resources)
				{
					if (resource.Type.Kind == SlangTypeKind.Resource)
					{
						if (IsStorageBuffer(resource.Type.Name))
							resources.Add(new ShaderResource(resource.Name, ResourceKind.StorageBuffer, (uint)resource.GetOffset(SlangParameterCategory.DescriptorTableSlot), (uint)resource.GetOffset(SlangParameterCategory.SubElementRegisterSpace), [], 0));

						continue;
					}

					var parameters = new List<ShaderParameter>();

					for (uint i = 0; i < resource.TypeLayout.ElementTypeLayout.FieldCount; i++)
					{
						var @field = resource.TypeLayout.ElementTypeLayout.GetFieldByIndex(i);

						if (!Enum.TryParse(@field.Type.Name, true, out ShaderParameter.ParamType type))
						{
							BerylConsole.Warning($"Unsupported shader parameter type '{@field.Type.Name}'.");
							continue;
						}

						ShaderValue? defaultValue = null;

						for (uint j = 0; j < @field.Variable.AttributeCount; j++)
						{
							var attribute = @field.Variable.GetAttribute(j);

							// Hacky
							switch (attribute.Name)
							{
								case "DefaultFloat":
									defaultValue = new ShaderValue.Float(attribute.GetArgumentValueFloat(0));
									break;

								case "DefaultInt":
									defaultValue = new ShaderValue.Int(attribute.GetArgumentValueInt(0));
									break;

								case "DefaultFloat2":
									defaultValue = new ShaderValue.Vector(attribute.GetArgumentValueFloat(0), attribute.GetArgumentValueFloat(1));
									break;

								case "DefaultFloat3":
									defaultValue = new ShaderValue.Vector(attribute.GetArgumentValueFloat(0), attribute.GetArgumentValueFloat(1), attribute.GetArgumentValueFloat(2));
									break;

								case "DefaultFloat4":
									defaultValue = new ShaderValue.Vector(attribute.GetArgumentValueFloat(0), attribute.GetArgumentValueFloat(1), attribute.GetArgumentValueFloat(2), attribute.GetArgumentValueFloat(3));
									break;

								case "DefaultTexture":
									defaultValue = new ShaderValue.SampledTexture2D(attribute.GetArgumentValueString(0));
									break;
							}
						}

						var parameter = new ShaderParameter(@field.Name, type, defaultValue);
						parameters.Add(parameter);

						if (type == ShaderParameter.ParamType.SampledTexture2D)
						{
							// Slang assigns separate descriptor slots to the wrapper's texture and sampler.
							for (uint j = 0; j < @field.TypeLayout.FieldCount; j++)
							{
								var member = @field.TypeLayout.GetFieldByIndex(j);
								ResourceKind kind = member.Type.Kind switch
								{
									SlangTypeKind.Resource => ResourceKind.TextureReadOnly,
									SlangTypeKind.SamplerState => ResourceKind.Sampler,
									_ => throw new NotSupportedException($"Unsupported sampled texture member '{member.Name}'.")
								};
								resources.Add(new ShaderResource(
									$"{resource.Name}.{@field.Name}.{member.Name}", kind,
									(uint)(resource.GetOffset(SlangParameterCategory.DescriptorTableSlot)
										+ @field.GetOffset(SlangParameterCategory.DescriptorTableSlot)
										+ member.GetOffset(SlangParameterCategory.DescriptorTableSlot)),
									(uint)resource.GetOffset(SlangParameterCategory.SubElementRegisterSpace),
									[parameter], 0));
							}
						}
					}

					if (resource.Name == "Parameters")
						MaterialParameters = parameters.ToImmutableArray();

					var elementType = resource.TypeLayout;

					uint size = (uint)elementType.ElementTypeLayout.GetSize(SlangParameterCategory.Uniform);

					if (size > 0)
					{
						resources.Add(new ShaderResource(
							resource.Name,
							ResourceKind.UniformBuffer,
							(uint)resource.GetOffset(SlangParameterCategory.DescriptorTableSlot),
							(uint)resource.GetOffset(SlangParameterCategory.SubElementRegisterSpace),
							parameters,
							size));
					}
				}

				Resources = resources.OrderBy(r => r.Set).ThenBy(r => r.Binding).ToImmutableArray();

				ResourceGroups = Resources
					.GroupBy(r => r.Set)
					.Select(g => new ShaderResourceGroup
					{
						Set = g.Key,
						Resources = g.OrderBy(r => r.Binding).ToImmutableArray(),
						LayoutElements = g.OrderBy(r => r.Binding)
							.Select(r => new ResourceLayoutElementDescription(r.Name, r.Kind, GetLayoutStages(r.Kind), r.Binding))
							.ToImmutableArray()
					})
					.ToImmutableArray();

				field = value;
				ID = Guid.NewGuid();
			}
			catch(Exception ex)
			{
				BerylConsole.Exception(ex);
				field = Material.Default.Shader.Source; // This recompiles, kinda dumb.
			}
		}
	}

	/// <summary> The shader's requested <see cref="RHI.CullingMode"/>. </summary>
	public CullingMode CullingMode { get; private set; } = CullingMode.Back;

	/// <summary> The shader's requested <see cref="ComparisonMode"/>. </summary>
	public ComparisonMode DepthComparison { get; private set; } = ComparisonMode.Less;

	/// <summary> Whether or not the shader wants to write to the depth buffer. </summary>
	public bool DepthWrite { get; private set; } = true;

	/// <summary> Whether or not the shader wants to blend with the destination color. </summary>
	public bool BlendEnabled { get; private set; }

	/// <summary> The blend operation used for the color channel. </summary>
	public BlendOperation ColorBlendOperation { get; private set; } = BlendOperation.Add;

	/// <summary> The blend operation used for the alpha channel. </summary>
	public BlendOperation AlphaBlendOperation { get; private set; } = BlendOperation.Add;

	/// <summary> The source blend factor used for the color channel. </summary>
	public BlendFactor ColorSourceBlendFactor { get; private set; } = BlendFactor.One;

	/// <summary> The destination blend factor used for the color channel. </summary>
	public BlendFactor ColorDestinationBlendFactor { get; private set; } = BlendFactor.Zero;

	/// <summary> The source blend factor used for the alpha channel. </summary>
	public BlendFactor AlphaSourceBlendFactor { get; private set; } = BlendFactor.One;

	/// <summary> The destination blend factor used for the alpha channel. </summary>
	public BlendFactor AlphaDestinationBlendFactor { get; private set; } = BlendFactor.Zero;

	/// <summary> The shader's resource definitions. </summary>
	public ImmutableArray<ShaderResource> Resources { get; private set; } = ImmutableArray<ShaderResource>.Empty;

	/// <summary> Material parameters, including resources that occupy no uniform buffer space. </summary>
	public ImmutableArray<ShaderParameter> MaterialParameters { get; private set; } = ImmutableArray<ShaderParameter>.Empty;

	/// <summary> The shader's resource definitions, grouped by set. </summary>
	public ImmutableArray<ShaderResourceGroup> ResourceGroups { get; private set; }

	/// <summary> The raw SPIR-V bytecode for each stage included in this shader. </summary>
	internal IReadOnlyDictionary<ShaderStages, byte[]> StageBytecode { get; private set; } = ImmutableDictionary<ShaderStages, byte[]>.Empty;

	private readonly Dictionary<string, Task<byte[]>> bufferReadbacks = new();

	/// <summary> Initializes a new instance of the <see cref="Shader"/> class. </summary>
	/// <param name="source">The slang source code.</param>
	/// <param name="name">The name of the shader. This is used to import this shader into other shaders.</param>
	public Shader(string source, string name = "None")
	{
		Name = name;
		Source = source;
	}

	/// <summary> Sets the data of a buffer by name. </summary>
	public void SetBuffer<T>(string name, ReadOnlySpan<T> buffer) where T : unmanaged
	{
		ReadOnlySpan<byte> bytes = MemoryMarshal.AsBytes(buffer);

		byte[] data = new byte[System.Math.Max(4, (bytes.Length + 3) & ~3)];
		bytes.CopyTo(data);

		NamedBufferCache.Instance.GetOrCreateStorageBuffer(name, (uint)data.Length);

		using var commandBuffer = CommandBufferPool.Shared.RentAuto();

		commandBuffer.Object.Begin();
		commandBuffer.Object.SetStructuredBuffer(name, data);
		commandBuffer.Object.End();

		ModuleManager.GetModule<RenderingModule>()?.SubmitCommandBuffer(commandBuffer.Object);

		bufferReadbacks.Remove(name);
	}

	/// <summary> Reads a buffer back from the GPU. </summary>
	public BufferReadback<T> ReadBuffer<T>(string name) where T : unmanaged => new(GetOrCreateComputeBufferReadback(name));

	private Task<byte[]> GetOrCreateComputeBufferReadback(string name)
	{
		if (bufferReadbacks.TryGetValue(name, out Task<byte[]>? existing))
			return existing;

		FrameCountedResource<IBuffer>? buffer = NamedBufferCache.Instance.GetStorageBuffer(name);
		IGraphicsDevice? device = ModuleManager.GetModule<RenderingModule>()?.Device;
		if (buffer == null || device == null)
		{
			BerylConsole.Warning($"Compute buffer '{name}' has not been uploaded yet.");
			return Task.FromResult(Array.Empty<byte>());
		}

		Task<byte[]> readback = device.ReadBufferAsync(buffer.Resource, 0, buffer.Resource.SizeInBytes);
		bufferReadbacks[name] = readback;
		return readback;
	}

	/// <summary> Queues this shader's compute stage for dispatching. </summary>
	public void EnqueueDispatch(uint x, uint y, uint z)
	{
		if (!StageBytecode.TryGetValue(ShaderStages.Compute, out byte[]? bytecode))
			return;

		bufferReadbacks.Clear();

		ShaderDescriptor shaderDescriptor = new(bytecode, ShaderStages.Compute, ID);
		ComputePipelineDescriptor pipelineDescriptor = new(shaderDescriptor, ResourceGroups.AsSpan());
		FrameCountedResource<IComputePipeline> pipeline = ComputePipelineCache.Instance.GetOrCreate(pipelineDescriptor);

		using var commandBuffer = CommandBufferPool.Shared.RentAuto();

		commandBuffer.Object.Begin();

		commandBuffer.Object.SetComputePipeline(pipeline.Resource);
		commandBuffer.Object.BindShaderResources(this, true);

		commandBuffer.Object.Dispatch(x, y, z);

		commandBuffer.Object.End();

		ModuleManager.GetModule<RenderingModule>()?.SubmitCommandBuffer(commandBuffer.Object);
	}

	private static bool TryParseBlendOperation(int value, out BlendOperation operation)
	{
		if (Enum.IsDefined(typeof(BlendOperation), value))
		{
			operation = (BlendOperation)value;
			return true;
		}

		BerylConsole.Warning($"Unsupported blend operation '{value}'.");
		operation = default;
		return false;
	}

	private static bool TryParseBlendFactor(int value, out BlendFactor factor)
	{
		if (Enum.IsDefined(typeof(BlendFactor), value))
		{
			factor = (BlendFactor)value;
			return true;
		}

		BerylConsole.Warning($"Unsupported blend factor '{value}'.");
		factor = default;
		return false;
	}

	private static bool IsStorageBuffer(string typeName) => typeName.Contains("StructuredBuffer", StringComparison.Ordinal) || typeName.Contains("ByteAddressBuffer", StringComparison.Ordinal);
	private static ShaderStages GetLayoutStages(ResourceKind kind) => kind == ResourceKind.StorageBuffer ? ShaderStages.Fragment | ShaderStages.Compute : ShaderStages.Vertex | ShaderStages.Fragment | ShaderStages.Compute;

	private static ShaderStages ToShaderStage(SlangStage stage) => stage switch
	{
		SlangStage.Vertex => ShaderStages.Vertex,
		SlangStage.Fragment => ShaderStages.Fragment,
		SlangStage.Compute => ShaderStages.Compute,
		_ => throw new NotSupportedException($"Slang stage '{stage}' has no corresponding {nameof(ShaderStages)}.")
	};
}

[ResourceLoader]
internal sealed class ShaderLoader : ResourceLoader<Shader>
{
	/// <inheritdoc/>
	public override Shader? LoadResource(byte[] data, string? name = null) => new(Encoding.UTF8.GetString(data), name ?? "None");
}
