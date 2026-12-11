// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)

using Beryl.Common.Standard;
using Beryl.Common.Resources;
using Beryl.Common.Utility;
using Beryl.Math;
using Beryl.RHI;
using Beryl.RHI.Resources;
using Beryl.Rendering.Resources;
using Beryl.Rendering.Resources.Caches;

namespace Beryl.Rendering;

/// <summary>
/// Extension methods for <see cref="ICommandBuffer"/> providing high-level drawing operations.
/// </summary>
public static class CommandBufferExtensions
{
	extension(ICommandBuffer cmd)
	{
		/// <summary> Sets a constant buffer of name <paramref name="bufferName"/> to <paramref name="data"/>. </summary>
		public void SetConstantBuffer(string bufferName, ReadOnlySpan<byte> data)
		{
			NamedBufferDescriptor key = new(bufferName, (uint)data.Length, BufferUsage.UniformBuffer | BufferUsage.Dynamic);
			FrameCountedResource<IBuffer> buffer = NamedBufferCache.Instance.GetOrCreate(key);

			if (buffer.Resource.SizeInBytes != data.Length)
			{
				BerylConsole.Warning($"Constant buffer '{bufferName}' is {buffer.Resource.SizeInBytes} bytes, but {data.Length} bytes were written.");
				return;
			}

			cmd.UpdateBuffer(buffer.Resource, 0, data);
		}

		/// <summary> Sets a structured buffer of name <paramref name="bufferName"/> to <paramref name="data"/>. </summary>
		public void SetStructuredBuffer(string bufferName, ReadOnlySpan<byte> data)
		{
			NamedBufferDescriptor key = new(bufferName, (uint)data.Length, BufferUsage.StorageBuffer | BufferUsage.Dynamic);
			FrameCountedResource<IBuffer> buffer = NamedBufferCache.Instance.GetOrCreate(key);

			if (buffer.Resource.SizeInBytes != data.Length)
			{
				BerylConsole.Warning($"Structured buffer '{bufferName}' is {buffer.Resource.SizeInBytes} bytes, but {data.Length} bytes were written.");
				return;
			}

			cmd.UpdateBuffer(buffer.Resource, 0, data);
		}

		/// <summary> Binds a shader's resources. </summary>
		public void BindShaderResources(Shader shader, bool compute = false, Material? material = null)
		{
			foreach (var group in shader.ResourceGroups)
			{
				using RentedArray<IBindableResource> boundResources = new(group.Resources.Length);

				int index = 0;

				foreach (var resource in group.Resources)
				{
					if (resource.Kind is ResourceKind.TextureReadOnly or ResourceKind.Sampler)
					{
						var parameter = resource.Parameters[0];
						Texture texture = GPUBuffer.GetTexture(material, parameter);

						if (resource.Kind == ResourceKind.Sampler)
							boundResources.Array[index++] = SamplerCache.Instance.GetOrCreate(new SamplerDescriptor(texture.Sampler)).Resource;
						else
						{
							var gpuTexture = TextureCache.Instance.GetOrCreate(new TextureDescriptor((uint)texture.Width, (uint)texture.Height, texture.Format, texture.Data.AsSpan(), texture.ID));
							boundResources.Array[index++] = TextureViewCache.Instance.GetOrCreate(new TextureViewDescriptor(gpuTexture.Resource)).Resource;
						}

						continue;
					}

					if (resource.Kind == ResourceKind.StorageBuffer)
					{
						FrameCountedResource<IBuffer>? storageBuffer = NamedBufferCache.Instance.GetStorageBuffer(resource.Name);
						if (storageBuffer == null)
						{
							BerylConsole.Warning($"Could not find compute buffer '{resource.Name}'.");
							storageBuffer = NamedBufferCache.Instance.GetOrCreateStorageBuffer(resource.Name, 4);
						}

						boundResources.Array[index++] = storageBuffer.Resource;
						continue;
					}

					var buffer = NamedBufferCache.Instance.Get(new NamedBufferDescriptor(resource.Name, resource.SizeInBytes, BufferUsage.UniformBuffer | BufferUsage.Dynamic));
					if (buffer?.Resource == null)
					{
						BerylConsole.Warning($"Could not find constant buffer '{resource.Name}'.");
						buffer = NamedBufferCache.Instance.GetOrCreate(new NamedBufferDescriptor(resource.Name, resource.SizeInBytes, BufferUsage.UniformBuffer | BufferUsage.Dynamic));
					}

					boundResources.Array[index++] = buffer.Resource;
				}

				var layout = ResourceLayoutCache.Instance.GetOrCreate(new ResourceLayoutDescriptor(group.LayoutElements.AsSpan()));

				var setKey = new ResourceDescriptor(layout.Resource, boundResources.Array.AsSpan(0, index));
				var set = ResourceSetCache.Instance.GetOrCreate(setKey);

				if (compute)
					cmd.SetComputeResourceSet(group.Set, set.Resource);
				else
					cmd.SetGraphicsResourceSet(group.Set, set.Resource);
			}
		}


		/// <summary> Draws a mesh with the given transform <see cref="Matrix4x4"/> and <see cref="Material"/>. </summary>
		public void DrawImmediate(ReadOnlySpan<Vector3> vertices, ReadOnlySpan<Vector3> normals, ReadOnlySpan<Vector2> uvs, ReadOnlySpan<uint> indices, Matrix4x4 transform, Material material, Guid? resourceID = null)
		{
			if (cmd.CurrentFramebuffer == null)
			{
				BerylConsole.Warning("Command Buffer requested draw without a target framebuffer.");
				return;
			}

			cmd.SetConstantBuffer("Parameters", Shader.DefaultsProvider.GetMaterialBuffer(material));
			cmd.SetConstantBuffer("Object", Shader.DefaultsProvider.GetObjectBuffer(transform));

			var pipelineKey = new PipelineDescriptor(
				passName: material.Shader.Pass,
				vertShader: new ShaderDescriptor(material.Shader.StageBytecode[ShaderStages.Vertex], ShaderStages.Vertex, material.Shader.ID),
				fragShader: new ShaderDescriptor(material.Shader.StageBytecode[ShaderStages.Fragment], ShaderStages.Fragment, material.Shader.ID),
				output: cmd.CurrentFramebuffer,
				resourceGroups: material.Shader.ResourceGroups.AsSpan(),
				cullingMode: material.Shader.CullingMode,
				depthInfo: new DepthInfo(material.Shader.DepthWrite, material.Shader.DepthComparison),
				blendInfo: new BlendInfo(
					colorOperation: material.Shader.ColorBlendOperation,
					colorSourceFactor: material.Shader.ColorSourceBlendFactor,
					colorDestinationFactor: material.Shader.ColorDestinationBlendFactor,
					alphaOperation: material.Shader.AlphaBlendOperation,
					alphaSourceFactor: material.Shader.AlphaSourceBlendFactor,
					alphaDestinationFactor: material.Shader.AlphaDestinationBlendFactor,
					enabled: material.Shader.BlendEnabled)
			);

			FrameCountedResource<RenderItem> renderItem = RenderItemCache.Instance.GetOrCreate(new RenderItemKey(vertices, normals, uvs, indices, pipelineKey, resourceID));

			cmd.SetPipeline(renderItem.Resource.Pipeline.Resource);
			cmd.SetVertexBuffer(0, renderItem.Resource.VertexBuffer);
			cmd.SetIndexBuffer(renderItem.Resource.IndexBuffer);

			BindShaderResources(cmd, material.Shader, material: material);

			cmd.DrawIndexed(renderItem.Resource.IndexCount);
		}

		/// <summary> Draws a full <see cref="IClientRenderable"/> including all submeshes. </summary>
		public void DrawImmediate(IClientRenderable renderable, Matrix4x4 transform)
		{
			if (renderable is Mesh { SubMeshes.IsEmpty: false } mesh)
			{
				foreach (var part in mesh.SubMeshes)
					cmd.DrawImmediate(part, transform);

				return;
			}

			cmd.DrawImmediate(renderable.Vertices.AsSpan(), renderable.Normals.AsSpan(), renderable.UVs.AsSpan(), renderable.Indices.AsSpan(), transform, renderable.Material, (renderable as Resource)?.ID);
		}
	}
}
