// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)

using Beryl.GUI.Widgets;
using Beryl.Rendering.Resources;

namespace Beryl.Editor.ResourceEditors;

[ResourceEditor]
internal sealed class ShaderResourceEditor : ResourceEditor<Shader>
{
	/// <inheritdoc/>
	public override Widget BuildResourceEditor(Shader resource) => new Label(resource.Name);
}
