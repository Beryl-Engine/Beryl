// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)


using Beryl.GUI.Widgets;
using System.Reflection;

namespace Beryl.Editor.Inspectors;

[Inspector]
internal sealed class FloatInspector : Inspector<float>
{
	/// <inheritdoc/>
	public override Widget BuildInspector(PropertyInfo info, float instance) => new Label(instance.ToString());
}
