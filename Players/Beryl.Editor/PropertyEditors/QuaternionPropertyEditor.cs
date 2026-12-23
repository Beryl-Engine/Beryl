// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)

using Beryl.GUI.Layouts;
using Beryl.GUI.Widgets;
using Beryl.Math;

namespace Beryl.Editor.PropertyEditors;

[PropertyEditor]
internal sealed class QuaternionPropertyEditor : PropertyEditor<Quaternion>
{
	private static readonly FloatPropertyEditor floatEditor = new();

	/// <inheritdoc/>
	public override Widget BuildPropertyEditor(Quaternion value, Action<Quaternion> setter)
	{
		Vector3 euler = value.ToEulerAngles();
		float radiansToDegrees = 180f / Mathematics.PI;
		float degreesToRadians = Mathematics.PI / 180f;

		void Update() => setter(Quaternion.FromEulerAngles(euler * degreesToRadians));

		Widget x = BuildComponent("X", floatEditor.BuildPropertyEditor(euler.X * radiansToDegrees, v =>
		{
			euler.X = v * degreesToRadians;
			Update();
		}));

		Widget y = BuildComponent("Y", floatEditor.BuildPropertyEditor(euler.Y * radiansToDegrees, v =>
		{
			euler.Y = v * degreesToRadians;
			Update();
		}));

		Widget z = BuildComponent("Z", floatEditor.BuildPropertyEditor(euler.Z * radiansToDegrees, v =>
		{
			euler.Z = v * degreesToRadians;
			Update();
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
