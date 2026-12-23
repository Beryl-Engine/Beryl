// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)

using Beryl.GUI.Layouts;
using Beryl.GUI.Widgets;
using Beryl.Math;

namespace Beryl.Editor.PropertyEditors;

[PropertyEditor]
internal sealed class Vector3PropertyEditor : PropertyEditor<Vector3>
{
	private static readonly FloatPropertyEditor floatEditor = new();

	/// <inheritdoc/>
	public override Widget BuildPropertyEditor(Vector3 value, Action<Vector3> setter)
	{
		Vector3 vector = value;

		Widget x = BuildComponent("X", floatEditor.BuildPropertyEditor(vector.X, v =>
		{
			vector.X = v;
			setter(vector);
		}));

		Widget y = BuildComponent("Y", floatEditor.BuildPropertyEditor(vector.Y, v =>
		{
			vector.Y = v;
			setter(vector);
		}));

		Widget z = BuildComponent("Z", floatEditor.BuildPropertyEditor(vector.Z, v =>
		{
			vector.Z = v;
			setter(vector);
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

[PropertyEditor]
internal sealed class Vector2PropertyEditor : PropertyEditor<Vector2>
{
	private static readonly FloatPropertyEditor floatEditor = new();

	/// <inheritdoc/>
	public override Widget BuildPropertyEditor(Vector2 value, Action<Vector2> setValue)
	{
		Vector2 vector = value;

		Widget x = BuildComponent("X", floatEditor.BuildPropertyEditor(vector.X, v =>
		{
			vector.X = v;
			setValue(vector);
		}));

		Widget y = BuildComponent("Y", floatEditor.BuildPropertyEditor(vector.Y, v =>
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
