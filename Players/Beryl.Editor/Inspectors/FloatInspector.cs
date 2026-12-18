// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)


using Beryl.GUI.Layouts;
using Beryl.GUI.Widgets;
using System.Reflection;

namespace Beryl.Editor.Inspectors;

[Inspector]
internal sealed class FloatInspector : Inspector<float>
{
	/// <inheritdoc/>
	public override Widget BuildInspector(PropertyInfo info, float instance) => new()
	{
		Layout = new ListLayout(ListLayout.ListDirection.Horizontal, 5f) { VerticalAlignment = ListLayout.AxisAlignment.Center },
		HorizontalSizePolicy = SizePolicy.Expanding,
		Children =
		{
			new Label(info.Name) { HorizontalSizePolicy = SizePolicy.Expanding },
			new Label(instance.ToString())
		}
	};
}
