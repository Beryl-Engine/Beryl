// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)

using Beryl.GUI.Layouts;
using Beryl.GUI.Widgets;
using Beryl.Math;

namespace Beryl.Editor.Inspectors;

[Inspector]
internal sealed class Vector3Inspector : Inspector<Vector3>
{
	private static readonly FloatInspector floatInspector = new();

	/// <inheritdoc/>
	public override Widget BuildInspector(Vector3 value, Action<Vector3> setValue)
	{
		Vector3 vector = value;

		Widget x = BuildComponent("X", floatInspector.BuildInspector(vector.X, v =>
		{
			vector.X = v;
			setValue(vector);
		}));

		Widget y = BuildComponent("Y", floatInspector.BuildInspector(vector.Y, v =>
		{
			vector.Y = v;
			setValue(vector);
		}));

		Widget z = BuildComponent("Z", floatInspector.BuildInspector(vector.Z, v =>
		{
			vector.Z = v;
			setValue(vector);
		}));

		return new Widget
		{
			Layout = new ListLayout(ListLayout.ListDirection.Horizontal, 5f) { VerticalAlignment = ListLayout.AxisAlignment.Center },
			Children = { x, y, z }
		};
	}

	private static Widget BuildComponent(string name, Widget editor) => new()
	{
		Layout = new ListLayout(ListLayout.ListDirection.Horizontal, 3f) { VerticalAlignment = ListLayout.AxisAlignment.Center },
		Children =
		{
			new Label(name),
			editor
		}
	};
}

[Inspector]
internal sealed class Vector2Inspector : Inspector<Vector2>
{
	private static readonly FloatInspector floatInspector = new();

	/// <inheritdoc/>
	public override Widget BuildInspector(Vector2 value, Action<Vector2> setValue)
	{
		Vector2 vector = value;

		Widget x = BuildComponent("X", floatInspector.BuildInspector(vector.X, v =>
		{
			vector.X = v;
			setValue(vector);
		}));

		Widget y = BuildComponent("Y", floatInspector.BuildInspector(vector.Y, v =>
		{
			vector.Y = v;
			setValue(vector);
		}));

		return new Widget
		{
			Layout = new ListLayout(ListLayout.ListDirection.Horizontal, 5f) { VerticalAlignment = ListLayout.AxisAlignment.Center },
			Children = { x, y }
		};
	}

	private static Widget BuildComponent(string name, Widget editor) => new()
	{
		Layout = new ListLayout(ListLayout.ListDirection.Horizontal, 3f) { VerticalAlignment = ListLayout.AxisAlignment.Center },
		Children =
		{
			new Label(name),
			editor
		}
	};
}
