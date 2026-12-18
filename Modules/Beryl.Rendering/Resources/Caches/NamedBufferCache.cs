// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)


using Beryl.Common;
using Beryl.Math;
using Beryl.RHI.Resources;

namespace Beryl.Rendering.Resources.Caches;

public sealed class NamedBufferCache : ResourceCache<NamedBufferCache, NamedBufferDescriptor, IBuffer>
{
	private const BufferUsage StorageBufferUsage = BufferUsage.StorageBuffer | BufferUsage.Dynamic;

	private readonly Dictionary<string, FrameCountedResource<IBuffer>> storageBuffers = [];

	/// <inheritdoc/>
	protected override IBuffer Create(NamedBufferDescriptor key) => ModuleManager.GetModule<RenderingModule>()!.Device.ResourceFactory.CreateBuffer(new BufferDescriptor(key.Size, key.Usage));

	/// <summary> Gets or creates the storage buffer named <paramref name="name"/>. </summary>
	public FrameCountedResource<IBuffer> GetOrCreateStorageBuffer(string name, uint size)
	{
		size = Mathematics.Max(size, (uint)4);

		var key = new NamedBufferDescriptor(name, size, StorageBufferUsage);
		FrameCountedResource<IBuffer> buffer = GetOrCreate(key);

		storageBuffers[name] = buffer;
		return buffer;
	}

	/// <summary> Gets the storage buffer named <paramref name="name"/> if it has been created. </summary>
	public FrameCountedResource<IBuffer>? GetStorageBuffer(string name)
	{
		if (!storageBuffers.TryGetValue(name, out FrameCountedResource<IBuffer>? buffer))
			return null;

		var key = new NamedBufferDescriptor(name, buffer.Resource.SizeInBytes, StorageBufferUsage);
		if (!Cache.ContainsKey(key.GetHashCode()))
		{
			storageBuffers.Remove(name);
			return null;
		}

		buffer.Touch();
		return buffer;
	}
}
