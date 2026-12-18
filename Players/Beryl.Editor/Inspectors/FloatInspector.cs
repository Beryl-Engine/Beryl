// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)

using Beryl.GUI.Widgets;

namespace Beryl.Editor.Inspectors;

[Inspector]
internal sealed class FloatInspector : Inspector<float>
{
	/// <inheritdoc/>
	public override Widget BuildInspector(float value, Action<float> setter)
	{
		LineEdit lineEdit = new(value.ToString());
		lineEdit.TextChanged += () =>
		{
			if (float.TryParse(lineEdit.Text, out float parsed))
				setter(parsed);
		};

		return lineEdit;
	}
}
