// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)

using Beryl.Common;
using Beryl.RHI.Resources;

namespace Beryl.Rendering.Resources.Caches;

public sealed class FramebufferCache : ResourceCache<FramebufferCache, FramebufferDescriptor, IFramebuffer>
{
	/// <inheritdoc/>
	protected override IFramebuffer Create(FramebufferDescriptor key) => ModuleManager.GetModule<RenderingModule>()!.Device.ResourceFactory.CreateFramebuffer(key);
}
